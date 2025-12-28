#pragma once
#include <stdint.h>

enum class SvfMode : uint8_t
{
    LowPass = 0,
    HighPass,
    BandPass,
    Notch,
    Peak
};

struct SVFParams
{
    uint8_t svfMode;  
    float   freq;
    float   res;
    float   drive;
};
