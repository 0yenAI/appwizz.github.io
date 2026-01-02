using System;

namespace io.github.azukimochi
{
    [Flags]
    public enum LightLimitControlType
    {
        Light = LightMin | LightMax,
        Saturation = 1 << 1,
        Unlit = 1 << 2,
        ColorTemperature = 1 << 3,
        LightMin = 1 << 4,
        LightMax = 1 << 5,
        Monochrome = 1 << 6,
        Emission = 1 << 7,
        
        Hue = 1 << 8,
        Value = 1 << 9,
        Gamma = 1 << 10,
        ShadowEnv = 1 << 11,
        VertexLight = 1 << 12,
        DistanceFade = 1 << 13,
        LightDirection = 1 << 14,
        
        // New Features
        RimLight = 1 << 15,
        MatCap = 1 << 16,
        Outline = 1 << 17,
        LocalLight = 1 << 18,
        // AFK is special, handled separately in logic, no specific ControlType needed for per-material animation, 
        // but if we want to toggle it via menu... maybe just a bool in settings is enough.
        // Actually AFK logic usually overrides other settings.

        AdditionalControls = Saturation | Unlit | ColorTemperature | Monochrome | Emission 
                           | Hue | Value | Gamma | ShadowEnv | VertexLight | DistanceFade | LightDirection
                           | RimLight | MatCap | Outline | LocalLight,
    }
}
