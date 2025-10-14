extern "C" __global__ void visualizer02(
    unsigned char* pixelOut,
    const float* magnitudes,
    int width,
    int height,
    int numBins,
    float timeSinceStart,
    float colorSpeed,
    float sensitivity,
    float baseHue,
    int style
)
{
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;
    if (x >= width || y >= height) return;

    int pix = (y * width + x) * 4;

    // non-linear mapping from x -> bin (gives more detail to low freqs)
    float fx = (float)x / (float)max(1, width - 1);
    float logPow = 0.6f; // <1 => more resolution at low end
    float binF = powf(fx, logPow) * (float)(numBins - 1);
    int bin = (int)binF;
    if (bin < 0) bin = 0;
    if (bin >= numBins) bin = numBins - 1;

    // compute a small global bass energy (first ~8% of bins)
    int bassBins = max(1, (int)(0.08f * (float)numBins));
    float bassSum = 0.0f;
    for (int i = 0; i < bassBins; ++i) bassSum += magnitudes[i];
    float bassEnergy = bassSum / (float)bassBins;
    // normalize/scale and make a pleasing pulse
    float bassPulse = powf(fminf(1.0f, bassEnergy * sensitivity * 2.0f), 0.5f);

    // sample magnitude and apply sensitivity
    float mag = magnitudes[bin] * sensitivity;
    if (mag < 0.0f) mag = 0.0f;

    // emphasize low bins more when bassPulse present
    float binWeight = 1.0f + 1.6f * bassPulse * (1.0f - ((float)bin / (float)max(1, numBins - 1)));

    // compute bar height (for bars style) with bass influence and small temporal wobble
    float wobble = 0.02f * sinf(timeSinceStart * 6.2831853f * (0.5f + fx)); // subtle motion
    int barHeight = (int)(mag * (float)height * (0.9f * binWeight + wobble));
    if (barHeight > height) barHeight = height;

    unsigned char r = 0, g = 0, b = 0, a = 255;

    if (style == 0) // vertical bars with bass bloom
    {
        bool isBar = (y >= (height - barHeight));
        if (isBar)
        {
            // hue depends on bin and time; bassPulse brightens and shifts hue slightly
            float hue = fmodf((float)bin / (float)max(1, numBins - 1) + timeSinceStart * colorSpeed * (0.2f + 0.8f * bassPulse), 1.0f);
            float rr = fabsf(sinf(6.2831853f * hue));
            float gg = fabsf(sinf(6.2831853f * (hue + 0.33f)));
            float bb = fabsf(sinf(6.2831853f * (hue + 0.66f)));
            // intensity scaled by mag and bassPulse
            float intensity = 0.5f + 0.5f * fminf(1.0f, mag * (1.0f + 1.5f * bassPulse));
            // additional vertical gradient for soft top glow
            float verticalFactor = ((float)(height - y) / (float)height);
            intensity *= (0.6f + 0.4f * verticalFactor);

            r = (unsigned char)fminf(255.0f, rr * 255.0f * intensity);
            g = (unsigned char)fminf(255.0f, gg * 255.0f * intensity);
            b = (unsigned char)fminf(255.0f, bb * 255.0f * intensity);

            // soft bass bloom: add a small amount to surrounding lower y pixels (cheap approach: brighten low y)
            if (bassPulse > 0.05f)
            {
                float bloom = 0.15f * bassPulse * (1.0f + verticalFactor);
                r = (unsigned char)fminf(255.0f, (float)r + bloom * 255.0f);
                g = (unsigned char)fminf(255.0f, (float)g + bloom * 255.0f);
                b = (unsigned char)fminf(255.0f, (float)b + bloom * 255.0f);
            }
        }
        else
        {
            // subtle background influenced by overall bass
            float bg = 8.0f * bassPulse * fx;
            r = (unsigned char)fminf(32.0f, bg * 16.0f);
            g = (unsigned char)fminf(32.0f, bg * 8.0f);
            b = (unsigned char)fminf(32.0f, bg * 4.0f);
        }
    }
    else if (style == 1) // radial but bass-driven pulsing center and angular color
    {
        float cx = (float)width * 0.5f;
        float cy = (float)height * 0.5f;
        float dx = (float)x - cx;
        float dy = (float)y - cy;
        float dist = sqrtf(dx*dx + dy*dy);
        float maxr = fminf(cx, cy);
        float t = dist / maxr;
        float angle = atan2f(dy, dx);
        float ang01 = (angle + 3.14159265f) / (2.0f * 3.14159265f);
        int bin2 = (int)(ang01 * (float)numBins) % numBins;
        float mag2 = magnitudes[bin2] * sensitivity;
        float intensity = fmaxf(0.0f, mag2 * (1.0f - t));
        // bass increases center intensity (pulse)
        intensity *= (1.0f + bassPulse * 1.8f * (1.0f - t));
        float hue = fmodf(ang01 + timeSinceStart * colorSpeed * (0.25f + 0.75f * bassPulse), 1.0f);
        r = (unsigned char)fminf(255.0f, fabsf(sinf(6.2831853f*hue)) * 255.0f * intensity);
        g = (unsigned char)fminf(255.0f, fabsf(sinf(6.2831853f*(hue+0.33f))) * 255.0f * intensity);
        b = (unsigned char)fminf(255.0f, fabsf(sinf(6.2831853f*(hue+0.66f))) * 255.0f * intensity);
    }
    else // style 2 heatmap with bass-driven saturation
    {
        float intensity = fminf(1.0f, mag);
        // map intensity to color ramp
        float t = intensity;
        float rr = fminf(1.0f, 2.0f * (t - 0.5f));
        float gg = fminf(1.0f, 2.0f * (0.5f - fabsf(t - 0.5f)));
        float bb = fminf(1.0f, 2.0f * (0.5f - (t < 0.5f ? t : 1.0f - t)));
        // bass adds overall warmth/saturation
        float warm = 1.0f + 1.2f * bassPulse;
        r = (unsigned char)fminf(255.0f, fminf(1.0f, rr * warm) * 255.0f);
        g = (unsigned char)fminf(255.0f, fminf(1.0f, gg) * 255.0f);
        b = (unsigned char)fminf(255.0f, fminf(1.0f, bb * (1.0f - 0.2f * bassPulse)) * 255.0f);
    }

    pixelOut[pix + 0] = r;
    pixelOut[pix + 1] = g;
    pixelOut[pix + 2] = b;
    pixelOut[pix + 3] = a;
}