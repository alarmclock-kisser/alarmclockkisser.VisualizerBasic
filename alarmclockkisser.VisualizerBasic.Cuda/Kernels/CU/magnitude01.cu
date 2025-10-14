extern "C" __global__ void magnitude01(const float2* fftIn, float* magOut, int numBins)
{
    int idx = blockIdx.x * blockDim.x + threadIdx.x;
    if (idx >= numBins) return;

    float2 v = fftIn[idx];
    // magnitude (fast enough)
    magOut[idx] = sqrtf(v.x * v.x + v.y * v.y);
}