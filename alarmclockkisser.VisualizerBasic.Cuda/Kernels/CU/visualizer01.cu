extern "C" __global__ void visualizer01(
    unsigned char* pixelOut,    // RGBA output, width*height*4 bytes
    const float* magnitudes,    // magnitudes array (numBins)
    int width,
    int height,
    int numBins,
    float timeSinceStart,
    float colorSpeed,
    float sensitivity,
    int style // 0 = bars, 1 = radial, 2 = heatmap (optional)
)
{
    int x = blockIdx.x * blockDim.x + threadIdx.x;
    int y = blockIdx.y * blockDim.y + threadIdx.y;
    if (x >= width || y >= height) return;

    int pix = (y * width + x) * 4;

    // Map x to bin index (linear)
    int bin = (int)((float)x / (float)width * (float)numBins);
    if (bin < 0) bin = 0;
    if (bin >= numBins) bin = numBins - 1;

    float mag = magnitudes[bin] * sensitivity;
    // clamp
    if (mag < 0.0f) mag = 0.0f;

    // compute bar height in pixels
    int barHeight = (int)(mag * (float)height);
    if (barHeight > height) barHeight = height;

    unsigned char r = 0, g = 0, b = 0, a = 255;

    if (style == 0) // vertical bars
    {
        bool isBar = (y >= (height - barHeight));
        if (isBar)
        {
            float hue = fmodf((float)x / (float)width + timeSinceStart * colorSpeed, 1.0f);
            float rr = fabsf(sinf(6.2831853f * hue));
            float gg = fabsf(sinf(6.2831853f * (hue + 0.33f)));
            float bb = fabsf(sinf(6.2831853f * (hue + 0.66f)));
            // simple intensity based on mag and vertical position for soft gradient
            float intensity = 0.6f + 0.4f * ((float)(height - y) / (float)height);
            r = (unsigned char)fminf(255.0f, rr * 255.0f * intensity);
            g = (unsigned char)fminf(255.0f, gg * 255.0f * intensity);
            b = (unsigned char)fminf(255.0f, bb * 255.0f * intensity);
        }
        else
        {
            r = g = b = 0;
        }
    }
    else if (style == 1) // radial magnitude (center to edge)
    {
        // map pixel to radius (0..1)
        float cx = (float)width * 0.5f;
        float cy = (float)height * 0.5f;
        float dx = (float)x - cx;
        float dy = (float)y - cy;
        float dist = sqrtf(dx*dx + dy*dy);
        float maxr = fminf(cx, cy);
        float t = dist / maxr; // 0 center -> 1 edge
        // sample bin by angle
        float angle = atan2f(dy, dx); // -pi..pi
        float ang01 = (angle + 3.14159265f) / (2.0f * 3.14159265f);
        int bin2 = (int)(ang01 * (float)numBins) % numBins;
        float mag2 = magnitudes[bin2] * sensitivity;
        float intensity = fmaxf(0.0f, mag2 * (1.0f - t));
        float hue = fmodf(ang01 + timeSinceStart * colorSpeed, 1.0f);
        r = (unsigned char)fminf(255.0f, fabsf(sinf(6.2831853f*hue)) * 255.0f * intensity);
        g = (unsigned char)fminf(255.0f, fabsf(sinf(6.2831853f*(hue+0.33f))) * 255.0f * intensity);
        b = (unsigned char)fminf(255.0f, fabsf(sinf(6.2831853f*(hue+0.66f))) * 255.0f * intensity);
    }
    else // style 2 heatmap
    {
        float intensity = fminf(1.0f, mag);
        // colormap: blue->cyan->yellow->red
        float t = intensity;
        float rr = fminf(1.0f, 2.0f * (t - 0.5f));
        float gg = fminf(1.0f, 2.0f * (0.5f - fabsf(t - 0.5f)));
        float bb = fminf(1.0f, 2.0f * (0.5f - (t < 0.5f ? t : 1.0f - t)));
        r = (unsigned char)(fminf(1.0f, rr) * 255.0f);
        g = (unsigned char)(fminf(1.0f, gg) * 255.0f);
        b = (unsigned char)(fminf(1.0f, bb) * 255.0f);
    }

    pixelOut[pix + 0] = r;
    pixelOut[pix + 1] = g;
    pixelOut[pix + 2] = b;
    pixelOut[pix + 3] = a;
}