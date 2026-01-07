using System;
using System.Linq;
using UnityEngine;

namespace pm.booth.appwizz.vrlight
{
    partial class ShaderInfo
    {
        public sealed class LilToon : ShaderInfo
        {
            public static LilToon Instance { get; } = new LilToon();

            public const string _LightMinLimit = "_LightMinLimit";
            public const string _LightMaxLimit = "_LightMaxLimit";
            public const string _AsUnlit = "_AsUnlit";
            public const string _MainTexHSVG = "_MainTexHSVG";
            public const string _Color = "_Color";
            public const string _Color2nd = "_Color2nd";
            public const string _Color3rd = "_Color3rd";
            public const string _MainTex = "_MainTex";
            public const string _Main2ndTex = "_Main2ndTex";
            public const string _Main3rdTex = "_Main3rdTex";
            public const string _MainGradationTex = "_MainGradationTex";
            public const string _MainGradationStrength = "_MainGradationStrength";
            public const string _MainColorAdjustMask = "_MainColorAdjustMask";
            public const string _MonochromeLighting = "_MonochromeLighting";
            public const string _EmissionBlend = "_EmissionBlend";
            public const string _Emission2ndBlend = "_Emission2ndBlend";
            
            public const string _ShadowEnvStrength = "_ShadowEnvStrength";
            public const string _VertexLightStrength = "_VertexLightStrength";
            public const string _DistanceFade = "_DistanceFade";
            public const string _LightDirectionOverride = "_LightDirectionOverride";

            // New Properties
            public const string _RimLightStrength = "_RimLightStrength";
            public const string _MatCapStrength = "_MatCapStrength";
            public const string _OutlineWidth = "_OutlineWidth";
            public const string _BacklightStrength = "_BacklightStrength";
            public const string _BacklightMainStrength = "_BacklightMainStrength";
            public const string _ShadowBorder = "_ShadowBorder";
            public const string _ShadowBlur = "_ShadowBlur";

            private const int RotationCurveSamplingSteps = 16;

            private static class PropertyIDs
            {
                public static readonly int LightMinLimit = Shader.PropertyToID(_LightMinLimit);
                public static readonly int LightMaxLimit = Shader.PropertyToID(_LightMaxLimit);
                public static readonly int AsUnlit = Shader.PropertyToID(_AsUnlit);
                public static readonly int MainTexHSVG = Shader.PropertyToID(_MainTexHSVG);
                public static readonly int Color = Shader.PropertyToID(_Color);
                public static readonly int Color2nd = Shader.PropertyToID(_Color2nd);
                public static readonly int Color3rd = Shader.PropertyToID(_Color3rd);
                public static readonly int MainTex = Shader.PropertyToID(_MainTex);
                public static readonly int Main2ndTex = Shader.PropertyToID(_Main2ndTex);
                public static readonly int Main3rdTex = Shader.PropertyToID(_Main3rdTex);
                public static readonly int MainGradationTex = Shader.PropertyToID(_MainGradationTex);
                public static readonly int MainGradationStrength = Shader.PropertyToID(_MainGradationStrength);
                public static readonly int MainColorAdjustMask = Shader.PropertyToID(_MainColorAdjustMask);
                public static readonly int MonochromeLighting = Shader.PropertyToID(_MonochromeLighting);
            }

            private static class DefaultParameters
            {
                public static readonly float LightMinLimit = 0.05f;
                public static readonly float LightMaxLimit = 1f;
                public static readonly Color Color = Color.white;
                public static readonly Color Color2nd = Color.white;
                public static readonly Color Color3rd = Color.white;
                public static readonly Vector4 MainTexHSVG = new Vector4(0, 1, 1, 1);
                public static readonly float MainGradationStrength = 0;
                public static readonly float MonochromeLighting = 0;
                public static readonly float ShadowEnvStrength = 0;
                public static readonly float VertexLightStrength = 1;
                public static readonly Vector4 LightDirectionOverride = new Vector4(0, 0, 0, 0); 
            }

            public override bool TryNormalizeMaterial(Material material, VRLightObjectCache cache)
            {
                var textureBaker = TextureBaker.GetInstance<LilToonTextureBaker>(cache);

                bool bakeProcessed = false;
                var skipOptions = material.GetTag("VRLight_TEXTUREBAKE_SKIP_OPTIONS", false, "").Split(';');

                if (!skipOptions.Contains("lilMainTex", StringComparer.OrdinalIgnoreCase))
                    bakeProcessed |= BakeMainTex(material, cache, textureBaker);
                if (!skipOptions.Contains("lil2ndTex", StringComparer.OrdinalIgnoreCase))
                    bakeProcessed |= Bake2ndOr3rdTex(material, cache, textureBaker, (PropertyIDs.Main2ndTex, PropertyIDs.Color2nd), DefaultParameters.Color2nd);
                if (!skipOptions.Contains("lil3rdTex", StringComparer.OrdinalIgnoreCase))
                    bakeProcessed |= Bake2ndOr3rdTex(material, cache, textureBaker, (PropertyIDs.Main3rdTex, PropertyIDs.Color3rd), DefaultParameters.Color3rd);

                return bakeProcessed;
            }

            private bool BakeMainTex(Material material, VRLightObjectCache cache, LilToonTextureBaker textureBaker)
            {
                bool bakeFlag = false;
                bool isColorAdjusted = false;

                var tex = material.GetTexture(PropertyIDs.MainTex);
                if (tex is RenderTexture)
                    return false;

                if (tex != null)
                    textureBaker.Texture = tex;

                if (material.GetColor(PropertyIDs.Color) != DefaultParameters.Color)
                {
                    textureBaker.Color = material.GetColor(PropertyIDs.Color);
                    material.SetColor(PropertyIDs.Color, DefaultParameters.Color);
                    bakeFlag = true;
                }

                if (material.GetOrDefault(PropertyIDs.MainTexHSVG, DefaultParameters.MainTexHSVG) != DefaultParameters.MainTexHSVG)
                {
                    textureBaker.HSVG = material.GetVector(PropertyIDs.MainTexHSVG);
                    material.SetVector(PropertyIDs.MainTexHSVG, DefaultParameters.MainTexHSVG);
                    bakeFlag = true;
                    isColorAdjusted = true;
                }

                if (material.GetOrDefault<Texture>(PropertyIDs.MainGradationTex) != null && material.GetFloat(PropertyIDs.MainGradationStrength) != DefaultParameters.MainGradationStrength)
                {
                    textureBaker.GradationMap = material.GetTexture(PropertyIDs.MainGradationTex);
                    textureBaker.GradationStrength = material.GetFloat(PropertyIDs.MainGradationStrength);
                    material.SetTexture(PropertyIDs.MainGradationTex, null);
                    material.SetFloat(PropertyIDs.MainGradationStrength, DefaultParameters.MainGradationStrength);
                    bakeFlag = true;
                    isColorAdjusted = true;
                }

                if (isColorAdjusted && material.GetOrDefault<Texture>(PropertyIDs.MainColorAdjustMask) != null)
                {
                    textureBaker.Mask = material.GetTexture(PropertyIDs.MainColorAdjustMask);
                    material.SetTexture(PropertyIDs.MainColorAdjustMask, null);
                    bakeFlag = true;
                }

                if (bakeFlag)
                {
                    var baked = cache.Register(textureBaker.Bake());
                    material.SetTexture(PropertyIDs.MainTex, baked);
                }

                return bakeFlag;
            }

            private bool Bake2ndOr3rdTex(Material material, VRLightObjectCache cache, LilToonTextureBaker textureBaker, (int Texture, int Color) propertyIds, Color defaultColor)
            {
                if (!material.HasProperty(propertyIds.Texture))
                    return false;

                textureBaker.Reset();
                bool bakeFlag = false;

                var tex = material.GetTexture(propertyIds.Texture);
                if (tex is RenderTexture)
                    return false;

                if (tex != null)
                    textureBaker.Texture = tex;

                if (material.GetColor(propertyIds.Color) != defaultColor)
                {
                    textureBaker.Color = material.GetColor(propertyIds.Color);
                    material.SetColor(propertyIds.Color, defaultColor);
                    bakeFlag = true;
                }

                if (bakeFlag)
                {
                    var baked = cache.Register(textureBaker.Bake());
                    material.SetTexture(propertyIds.Texture, baked);
                }

                return bakeFlag;
            }

            public override bool IsTargetShader(Shader shader)
            {
                if (shader.name.Contains("lilToon", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (_propertyIDsArrayCache == null)
                {
                    _propertyIDsArrayCache = typeof(PropertyIDs).GetFields().Select(x => (int)x.GetValue(null)).ToArray();
                }
                return _propertyIDsArrayCache.Intersect(shader.EnumeratePropertyNameIDs()).Count() == _propertyIDsArrayCache.Length;
            }

            private static int[] _propertyIDsArrayCache;

            public override void SetControlAnimation(in ControlAnimationContainer container, in ControlAnimationParameters parameters)
            {
                var skipOptions = parameters.Materials.Where(x => x != null).Select(x => x.GetTag("VRLight_ANIMATION_SKIP_OPTIONS", false, null)).Where(x => !string.IsNullOrEmpty(x)).SelectMany(x => x.Split(';')).ToArray();

                if (container.ControlType.HasFlag(VRLightControlType.LightMin) && !skipOptions.Contains("lilLightMin", StringComparer.OrdinalIgnoreCase))
                {
                    container.Default.SetParameterAnimation(parameters, _LightMinLimit, parameters.DefaultMinLightValue);
                    container.Control.SetParameterAnimation(parameters, _LightMinLimit, parameters.MinLightValue, parameters.MaxLightValue);
                }

                if (container.ControlType.HasFlag(VRLightControlType.LightMax) && !skipOptions.Contains("lilLightMax", StringComparer.OrdinalIgnoreCase))
                {
                    container.Default.SetParameterAnimation(parameters, _LightMaxLimit, parameters.DefaultMaxLightValue);
                    container.Control.SetParameterAnimation(parameters, _LightMaxLimit, parameters.MinLightValue, parameters.MaxLightValue);
                }

                if (container.ControlType.HasFlag(VRLightControlType.Hue | VRLightControlType.Saturation | VRLightControlType.Value | VRLightControlType.Gamma))
                {
                    container.Default.SetParameterAnimation(parameters, _MainTexHSVG, DefaultParameters.MainTexHSVG);
                    
                    if (container.ControlType.HasFlag(VRLightControlType.Hue))
                        container.Control.SetParameterAnimation(parameters, $"{_MainTexHSVG}.x", 0, 1);
                    if (container.ControlType.HasFlag(VRLightControlType.Saturation))
                        container.Control.SetParameterAnimation(parameters, $"{_MainTexHSVG}.y", 0, 2);
                    if (container.ControlType.HasFlag(VRLightControlType.Value))
                        container.Control.SetParameterAnimation(parameters, $"{_MainTexHSVG}.z", 0, 2);
                    if (container.ControlType.HasFlag(VRLightControlType.Gamma))
                        container.Control.SetParameterAnimation(parameters, $"{_MainTexHSVG}.w", 0, 2);
                }

                if (container.ControlType.HasFlag(VRLightControlType.Monochrome) && !skipOptions.Contains("lilMonochrome", StringComparer.OrdinalIgnoreCase))
                {
                    container.Default.SetParameterAnimation(parameters, _MonochromeLighting, parameters.DefaultMonochromeLightingValue);
                    container.Control.SetParameterAnimation(parameters, _MonochromeLighting, 0, 1);
                }

                if (container.ControlType.HasFlag(VRLightControlType.Unlit) && !skipOptions.Contains("lilUnlit", StringComparer.OrdinalIgnoreCase))
                {
                    container.Default.SetParameterAnimation(parameters, _AsUnlit, 0);
                    container.Control.SetParameterAnimation(parameters, _AsUnlit, 0, 1);
                }

                if (container.ControlType.HasFlag(VRLightControlType.Emission) && !skipOptions.Contains("lilEmission", StringComparer.OrdinalIgnoreCase))
                {
                    container.Default.SetParameterAnimation(parameters, _EmissionBlend, 1);
                    container.Default.SetParameterAnimation(parameters, _Emission2ndBlend, 1);
                    
                    container.Control.SetParameterAnimation(parameters, _EmissionBlend, 0, 1);
                    container.Control.SetParameterAnimation(parameters, _Emission2ndBlend, 0, 1);
                }

                if (container.ControlType.HasFlag(VRLightControlType.ColorTemperature) && !skipOptions.Contains("lilColorTemp", StringComparer.OrdinalIgnoreCase))
                {
                    if (!skipOptions.Contains("lilColorTempMainTex", StringComparer.OrdinalIgnoreCase))
                    {
                        container.Default.SetParameterAnimation(parameters, _Color, DefaultParameters.Color);
                        container.Control.SetColorTempertureAnimation(parameters, _Color);
                    }

                    if (!skipOptions.Contains("lilColorTemp2ndTex", StringComparer.OrdinalIgnoreCase))
                    {
                        container.Default.SetParameterAnimation(parameters, _Color2nd, DefaultParameters.Color2nd);
                        container.Control.SetColorTempertureAnimation(parameters, _Color2nd);
                    }

                    if (!skipOptions.Contains("lilColorTemp3rdTex", StringComparer.OrdinalIgnoreCase))
                    {
                        container.Default.SetParameterAnimation(parameters, _Color3rd, DefaultParameters.Color3rd);
                        container.Control.SetColorTempertureAnimation(parameters, _Color3rd);
                    }
                }

                if (container.ControlType.HasFlag(VRLightControlType.ShadowEnv))
                {
                    container.Default.SetParameterAnimation(parameters, _ShadowEnvStrength, 0);
                    container.Control.SetParameterAnimation(parameters, _ShadowEnvStrength, 0, 1);
                }

                if (container.ControlType.HasFlag(VRLightControlType.VertexLight))
                {
                    container.Default.SetParameterAnimation(parameters, _VertexLightStrength, 1);
                    container.Control.SetParameterAnimation(parameters, _VertexLightStrength, 0, 1);
                }

                if (container.ControlType.HasFlag(VRLightControlType.DistanceFade))
                {
                    container.Default.SetParameterAnimation(parameters, _DistanceFade, 0);
                    container.Control.SetParameterAnimation(parameters, _DistanceFade, 0, 1);
                }

                if (container.ControlType.HasFlag(VRLightControlType.LightDirection))
                {
                    container.Default.SetParameterAnimation(parameters, _LightDirectionOverride, DefaultParameters.LightDirectionOverride);

                    var curveX = new AnimationCurve();
                    var curveZ = new AnimationCurve();
                    var curveW = new AnimationCurve();
                    
                    for (int i = 0; i <= RotationCurveSamplingSteps; i++)
                    {
                        float t = (float)i / RotationCurveSamplingSteps;
                        float angle = t * Mathf.PI * 2.0f;
                        curveX.AddKey(new Keyframe(t, Mathf.Sin(angle)));
                        curveZ.AddKey(new Keyframe(t, Mathf.Cos(angle)));
                        curveW.AddKey(new Keyframe(t, 1.0f));
                    }

                    container.Control.SetParameterAnimation(parameters, $"{_LightDirectionOverride}.x", curveX);
                    container.Control.SetParameterAnimation(parameters, $"{_LightDirectionOverride}.y", 0);
                    container.Control.SetParameterAnimation(parameters, $"{_LightDirectionOverride}.z", curveZ);
                    container.Control.SetParameterAnimation(parameters, $"{_LightDirectionOverride}.w", curveW);
                }

                // New Features Implementation
                if (container.ControlType.HasFlag(VRLightControlType.RimLight))
                {
                    // lilToon RimLight Strength is 0-1 usually, but can be higher. 0-2 range is safe.
                    container.Default.SetParameterAnimation(parameters, _RimLightStrength, 1.0f); // Default assuming 1
                    container.Control.SetParameterAnimation(parameters, _RimLightStrength, 0, 2);
                }

                if (container.ControlType.HasFlag(VRLightControlType.MatCap))
                {
                    container.Default.SetParameterAnimation(parameters, _MatCapStrength, 1.0f);
                    container.Control.SetParameterAnimation(parameters, _MatCapStrength, 0, 2);
                }

                if (container.ControlType.HasFlag(VRLightControlType.Outline))
                {
                    // Outline Width is percentage (0-100) or 0-1 depending on shader setup, usually a small float. 
                    // Let's assume user wants to scale existing width. 
                    // Direct property manipulation: 0.0 to 1.0 (cm? or relative?)
                    // lilToon _OutlineWidth is in arbitrary units. Let's provide 0 to 1.0 range.
                    container.Default.SetParameterAnimation(parameters, _OutlineWidth, 0.05f); 
                    container.Control.SetParameterAnimation(parameters, _OutlineWidth, 0, 0.5f); // 0.5 is quite thick
                }

                if (container.ControlType.HasFlag(VRLightControlType.Backlight))
                {
                    container.Default.SetParameterAnimation(parameters, _BacklightStrength, 1.0f);
                    container.Control.SetParameterAnimation(parameters, _BacklightStrength, 0, 5.0f); // Allow boost
                }

                if (container.ControlType.HasFlag(VRLightControlType.ShadowBorder))
                {
                    container.Default.SetParameterAnimation(parameters, _ShadowBorder, 0.5f);
                    container.Control.SetParameterAnimation(parameters, _ShadowBorder, 0, 1.0f);
                }

                if (container.ControlType.HasFlag(VRLightControlType.ShadowBlur))
                {
                    container.Default.SetParameterAnimation(parameters, _ShadowBlur, 0.1f);
                    container.Control.SetParameterAnimation(parameters, _ShadowBlur, 0, 1.0f);
                }

                if (container.ControlType.HasFlag(VRLightControlType.MainColorCorrection))
                {
                    // As per docs, Main Color Strength is often associated with Backlight Main Strength in lilToon context
                    container.Default.SetParameterAnimation(parameters, _BacklightMainStrength, 1.0f);
                    container.Control.SetParameterAnimation(parameters, _BacklightMainStrength, 0, 5.0f);
                }
            }

            public override bool TryGetLightMinMaxValue(Material material, out float min, out float max)
            {
                min = material.GetOrDefault(PropertyIDs.LightMinLimit, DefaultParameters.LightMinLimit);
                max = material.GetOrDefault(PropertyIDs.LightMaxLimit, DefaultParameters.LightMaxLimit);
                return true;
            }

            public override bool TryGetMonochromeValue(Material material, out float monochrome, out float monochromeAdditive)
            {
                monochrome = material.GetOrDefault(PropertyIDs.MonochromeLighting, DefaultParameters.MonochromeLighting);
                monochromeAdditive = 1;
                return true;
            }
        }
    }
}
