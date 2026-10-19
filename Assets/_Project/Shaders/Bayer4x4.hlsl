#ifndef BAYER_4X4_INCLUDED
#define BAYER_4X4_INCLUDED

void Bayer4x4_float(float2 UV,
                    float2 ScreenSize,
                    out float Result)
{
    float2 pixel = floor(UV * ScreenSize);

    int x = (int) pixel.x & 3;
    int y = (int) pixel.y & 3;

    const float bayer[16] =
    {
        0, 8, 2, 10,
        12, 4, 14, 6,
         3, 11, 1, 9,
        15, 7, 13, 5
    };

    Result = bayer[y * 4 + x] / 16.0;
}

#endif