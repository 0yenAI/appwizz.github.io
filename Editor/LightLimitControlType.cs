using System;

namespace pm.booth.appwizz.vrlight
{
    [Flags]
    public enum VRLightControlType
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
        Backlight = 1 << 19,
        ShadowBorder = 1 << 20,
        ShadowBlur = 1 << 21,
        MainColorCorrection = 1 << 22,

        // Modified: Removed LightDirection from AdditionalControls so it appears in Main Menu by default
        AdditionalControls = Saturation | Unlit | ColorTemperature | Monochrome | Emission 
                           | Hue | Value | Gamma | ShadowEnv | VertexLight | DistanceFade 
                           | RimLight | MatCap | Outline | LocalLight | Backlight 
                           | ShadowBorder | ShadowBlur | MainColorCorrection,
    }
}