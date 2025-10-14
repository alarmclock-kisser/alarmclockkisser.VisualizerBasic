extern "C" __global__ void magnitude02(
    const float2* fftIn,   // input complex spectrum (float2)
    float* magnitudes,     // output magnitudes (float)
    int numBins
)
{
    int i = blockIdx.x * blockDim.x + threadIdx.x;
    if (i >= numBins) return;

    // raw magnitude
    float2 v = fftIn[i];
    float mag = sqrtf(v.x * v.x + v.y * v.y);

    // neighbour smoothing (simple 3-tap filter)
    float left = 0.0f, right = 0.0f;
    if (i > 0)
    {
        float2 lv = fftIn[i - 1];
        left = sqrtf(lv.x * lv.x + lv.y * lv.y);
    }
    if (i + 1 < numBins)
    {
        float2 rv = fftIn[i + 1];
        right = sqrtf(rv.x * rv.x + rv.y * rv.y);
    }

    float smooth = 0.6f * mag + 0.2f * left + 0.2f * right;

    // gentle frequency-dependent scaling: emphasize lower bins a bit
    float binNorm = (float)i / (float)max(1, numBins - 1);
    float lowBoost = 1.0f + 0.8f * (1.0f - binNorm); // stronger boost for low bins
    smooth *= lowBoost;

    // log compression for perceptual scaling and dynamic-range control
    float compressed = logf(1.0f + 4.0f * smooth);

    // small soft-clamp to avoid NaN/Inf
    if (!isfinite(compressed)) compressed = 0.0f;

    magnitudes[i] = compressed;
}