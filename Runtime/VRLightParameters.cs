using System;
using UnityEngine;

namespace pm.booth.appwizz.vrlight
{
    [Serializable]
    public class VRLightParameters
    {
        public bool IsDefaultUse  = false;
        public bool IsValueSave = false;
        public bool OverwriteDefaultLightMinMax = true;

        [Range(0, 1)]
        public float DefaultLightValue = 0.5f;

        [Range(0, 1)]
        public float DefaultMinLightValue = 0.0f;

        [Range(0, 1)]
        public float DefaultMaxLightValue = 1.0f;

        [Range(0, 10)]
        public float MaxLightValue = 1.0f;

        [Range(0, 10)]
        public float MinLightValue = 0.0f;

        [Obsolete] public int TargetShader = 0;

        public TargetShaders TargetShaders = TargetShaders.Everything;

        public bool AllowColorTempControl = false;
        public bool AllowSaturationControl = false;
        public bool AllowMonochromeControl = false;
        public bool AllowUnlitControl = false;
        public bool AllowEmissionControl = false;

        // Advanced Controls
        public bool AllowHueControl = false;
        public bool AllowValueControl = false;
        public bool AllowGammaControl = false;
        public bool AllowShadowEnvControl = false;
        public bool AllowVertexLightControl = false;
        public bool AllowDistanceFadeControl = false;
        public bool AllowLightDirectionControl = false;

        // New Feature Controls
        public bool AllowRimLightControl = false;
        public bool AllowMatCapControl = false;
        public bool AllowOutlineControl = false;
        public bool AllowLocalLightControl = false;
        public bool AllowBacklightControl = false;
        public bool AllowShadowBorderControl = false;
        public bool AllowShadowBlurControl = false;
        public bool AllowMainColorCorrection = false;
        public bool AllowAFKControl = false; // AFK Darken Mode

        public bool AddResetButton = false;
        
        [Range(0,1)]
        public float InitialTempControlValue = 0.5f;

        [Range(0,1)]
        public float InitialSaturationControlValue = 0.5f;

        [Range(0,1)]
        public float InitialHueControlValue = 0.5f;

        [Range(0,1)]
        public float InitialValueControlValue = 0.5f;

        [Range(0,1)]
        public float InitialGammaControlValue = 0.5f;
        
        [Range(0,1)]
        public float InitialMonochromeControlValue = 0.0f;

        [Range(0,1)]
        public float DefaultMonochromeLightingValue = 0.0f;

        [Range(0,1)]
        public float DefaultMonochromeAdditiveLightingValue = 0.0f;
        
        [Range(0,1)]
        public float InitialUnlitControlValue = 0.0f;

        [Range(0,1)]
        public float InitialShadowEnvControlValue = 0.5f;

        [Range(0,1)]
        public float InitialVertexLightControlValue = 0.5f;

        [Range(0,1)]
        public float InitialDistanceFadeControlValue = 0.0f;

        [Range(0,1)]
        public float InitialLightDirectionControlValue = 0.5f;

        [Range(0,1)]
        public float InitialRimLightControlValue = 0.5f;

        [Range(0,1)]
        public float InitialMatCapControlValue = 0.5f;

        [Range(0,1)]
        public float InitialOutlineControlValue = 0.5f;

        [Range(0,1)]
        public float InitialLocalLightControlValue = 0.0f;

        [Range(0,1)]
        public float InitialBacklightControlValue = 0.5f;

        [Range(0,1)]
        public float InitialShadowBorderControlValue = 0.5f;

        [Range(0,1)]
        public float InitialShadowBlurControlValue = 0.5f;

        [Range(0,1)]
        public float InitialMainColorCorrectionControlValue = 0.5f;
        
        public bool IsSeparateLightControl = false;

        public bool IsGroupingAdditionalControls = true;
    }
}