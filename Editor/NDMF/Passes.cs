using System;
using System.Collections.Generic;
using gomoru.su;
using nadena.dev.modular_avatar.core;
using nadena.dev.ndmf;
using nadena.dev.ndmf.fluent;
using UnityEditor.Animations;
using UnityEngine;
using Object = UnityEngine.Object;

namespace pm.booth.appwizz.vrlight
{
    internal static partial class Passes
    {
        public static void RunningPasses(Sequence sequence)
        {
            sequence
                .Run(CheckConflictPass.Instance).Then
                .Run(CollectTargetRenderers).Then
                .Run(CloningMaterials).Then
                .Run(NormalizeMaterials).Then
                .Run(CheckMixedShadersPass.Instance).Then
                .Run(GenerateAdditionalControl).Then
                .Run(GenerateAnimations).Then
                .Run(Finalize);
        }

        public readonly static CollectTargetRenderersPass CollectTargetRenderers = CollectTargetRenderersPass.Instance;
        public readonly static CloningMaterialsPass CloningMaterials = CloningMaterialsPass.Instance;
        public readonly static NormalizeMaterialsPass NormalizeMaterials = NormalizeMaterialsPass.Instance;
        public readonly static GenerateAdditionalControlPass GenerateAdditionalControl = GenerateAdditionalControlPass.Instance;
        public readonly static GenerateAnimationsPass GenerateAnimations = GenerateAnimationsPass.Instance;
        public readonly static FinalizePass Finalize = FinalizePass.Instance;

        internal const string ParameterName_Toggle = "VRLightEnable";
        internal const string ParameterName_Value = "VRLightValue";
        internal const string ParameterName_Min = "VRLightMin";
        internal const string ParameterName_Max = "VRLightMax";
        internal const string ParameterName_Saturation = "VRLightSaturation";
        internal const string ParameterName_Unlit = "VRLightUnlit";
        internal const string ParameterName_ColorTemp = "VRLightColorTemp";
        internal const string ParameterName_Emission = "VRLightEmission";
        internal const string ParameterName_Reset = "VRLightReset";
        internal const string ParameterName_Monochrome = "VRLightMonochrome";
        
        // New Parameters
        internal const string ParameterName_Hue = "VRLightHue";
        internal const string ParameterName_Brightness = "VRLightBrightness";
        internal const string ParameterName_Gamma = "VRLightGamma";
        internal const string ParameterName_ShadowEnv = "VRLightShadowEnv";
        internal const string ParameterName_VertexLight = "VRLightVertexLight";
        internal const string ParameterName_DistanceFade = "VRLightDistFade";
        internal const string ParameterName_LightDirection = "VRLightDir";
        
        // New Feature Parameters
        internal const string ParameterName_RimLight = "VRLightRim";
        internal const string ParameterName_MatCap = "VRLightMatCap";
        internal const string ParameterName_Outline = "VRLightOutline";
        internal const string ParameterName_LocalLight = "VRLightLocalLight";
        internal const string ParameterName_Backlight = "VRLightBacklight";
        internal const string ParameterName_ShadowBorder = "VRLightShadowBorder";
        internal const string ParameterName_ShadowBlur = "VRLightShadowBlur";
        internal const string ParameterName_MainColorCorrection = "VRLightMainColorCorr";


        private static Session GetSession(BuildContext context)
        {
            var session = context.GetState<Session>();
            session.InitializeSession(context);
            return session;
        }

        private static VRLightObjectCache GetObjectCache(BuildContext context)
        {
            var cache = context.GetState<VRLightObjectCache>();
            if (cache.Container != context.AssetContainer)
                cache.Container = context.AssetContainer;
            return cache;
        }

        internal abstract class VRLightBasePass<TPass> : Pass<TPass> where TPass : Pass<TPass>, new()
        {
            protected VRLightObjectCache Cache => _cache;
            protected Session Session => _session;
            private VRLightObjectCache _cache;
            private Session _session;

            protected virtual bool IsForceRun { get; } = false;

            protected override void Execute(BuildContext context)
            {
                var session = GetSession(context);
                if (session.Settings == null || (!IsForceRun && session.Cancel))
                    return;
                _session = session;
                var cache = _cache = GetObjectCache(context);

                Execute(context, session, cache);
            }

            protected abstract void Execute(BuildContext context, Session session, VRLightObjectCache cache);
        }

        internal sealed class Session
        {
            public VRLightSettings Settings;
            public VRLightParameters Parameters;
            public ControlAnimationContainer[] Controls;
            public AnimatorController Controller;
            public VRLightControlType TargetControl;
            public HashSet<Renderer> TargetRenderers;
            public DirectBlendTree DirectBlendTree;
            public List<ParameterConfig> AvatarParameters;

            public bool Cancel { get; set; } = false;

            public HashSet<Object> Excludes;

            private bool _initialized;

            public void InitializeSession(BuildContext context)
            {
                InitializeSession(context.AvatarRootObject.GetComponentInChildren<VRLightSettings>(), GetObjectCache(context));
            }

            public void InitializeSession(VRLightSettings settings, VRLightObjectCache cache)
            {
                if (_initialized)
                    return;

                Controller = new AnimatorController() { name = "VRLight Controller" }.AddTo(cache);
                DirectBlendTree = new DirectBlendTree();
                Settings = settings;
                var parameters = Parameters = Settings?.Parameters ?? new VRLightParameters();
                Excludes = new HashSet<Object>(Settings?.Excludes ?? (IEnumerable<Object>)Array.Empty<Object>());
                var targetControl = VRLightControlType.Light;
                List<ControlAnimationContainer> controls = new List<ControlAnimationContainer>();
                var defaultAnimation = new AnimationClip() { name = "Default" };
                AvatarParameters = new List<ParameterConfig>();

                if (!parameters.IsSeparateLightControl)
                {
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Light, Localization.S("ExpressionMenu.light"), "Light", ParameterName_Value, parameters.DefaultLightValue, Icons.Light, defaultAnimation));
                }
                else
                {
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.LightMin, Localization.S("ExpressionMenu.light_min"), "Min Light", ParameterName_Min, parameters.DefaultMinLightValue, Icons.Light_Min, defaultAnimation));
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.LightMax, Localization.S("ExpressionMenu.light_max"), "Max Light", ParameterName_Max, parameters.DefaultMaxLightValue, Icons.Light_Max, defaultAnimation));
                }

                if (parameters.AllowColorTempControl)
                {
                    targetControl |= VRLightControlType.ColorTemperature;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.ColorTemperature, Localization.S("ExpressionMenu.color_temp"), "ColorTemp", ParameterName_ColorTemp, parameters.InitialTempControlValue, Icons.Temp, defaultAnimation));
                }

                if (parameters.AllowSaturationControl)
                {
                    targetControl |= VRLightControlType.Saturation;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Saturation, Localization.S("ExpressionMenu.saturation"), "Saturation", ParameterName_Saturation, parameters.InitialSaturationControlValue, Icons.Color, defaultAnimation));
                }

                if (parameters.AllowUnlitControl)
                {
                    targetControl |= VRLightControlType.Unlit;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Unlit, Localization.S("ExpressionMenu.unlit"),  "Unlit", ParameterName_Unlit, parameters.InitialUnlitControlValue, Icons.Unlit, defaultAnimation));
                }

                if (parameters.AllowMonochromeControl)
                {
                    targetControl |= VRLightControlType.Monochrome;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Monochrome, Localization.S("ExpressionMenu.monochrome"), "Monochrome", ParameterName_Monochrome, parameters.InitialMonochromeControlValue, Icons.Monochrome, defaultAnimation));
                }

                if (parameters.AllowEmissionControl)
                {
                    targetControl |= VRLightControlType.Emission;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Emission, Localization.S("ExpressionMenu.emission"), "Emission", ParameterName_Emission, 1.0f, Icons.Emission, defaultAnimation));
                }

                if (parameters.AllowHueControl)
                {
                    targetControl |= VRLightControlType.Hue;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Hue, Localization.S("label.hue"), "Hue", ParameterName_Hue, parameters.InitialHueControlValue, Icons.Color, defaultAnimation)); // Reused Color Icon
                }
                if (parameters.AllowValueControl)
                {
                    targetControl |= VRLightControlType.Value;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Value, Localization.S("label.value"), "Value", ParameterName_Brightness, parameters.InitialValueControlValue, Icons.Light, defaultAnimation)); // Reused Light Icon
                }
                if (parameters.AllowGammaControl)
                {
                    targetControl |= VRLightControlType.Gamma;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Gamma, Localization.S("label.gamma"), "Gamma", ParameterName_Gamma, parameters.InitialGammaControlValue, Icons.Light, defaultAnimation)); // Reused Light Icon
                }
                if (parameters.AllowShadowEnvControl)
                {
                    targetControl |= VRLightControlType.ShadowEnv;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.ShadowEnv, Localization.S("label.shadow_env"), "ShadowEnv", ParameterName_ShadowEnv, parameters.InitialShadowEnvControlValue, Icons.Light_Min, defaultAnimation)); // Reused Light_Min Icon
                }
                if (parameters.AllowVertexLightControl)
                {
                    targetControl |= VRLightControlType.VertexLight;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.VertexLight, Localization.S("label.vertex_light"), "VertexLight", ParameterName_VertexLight, parameters.InitialVertexLightControlValue, Icons.Light, defaultAnimation)); // Reused Light Icon
                }
                if (parameters.AllowDistanceFadeControl)
                {
                    targetControl |= VRLightControlType.DistanceFade;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.DistanceFade, Localization.S("label.distance_fade"), "DistanceFade", ParameterName_DistanceFade, parameters.InitialDistanceFadeControlValue, Icons.Unlit, defaultAnimation)); // Reused Unlit Icon (Transparancy-ish)
                }
                if (parameters.AllowLightDirectionControl)
                {
                    targetControl |= VRLightControlType.LightDirection;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.LightDirection, Localization.S("label.light_direction"), "LightDirection", ParameterName_LightDirection, parameters.InitialLightDirectionControlValue, Icons.Settings, defaultAnimation)); // Use Settings Icon as generic
                }

                // New Features Registration
                if (parameters.AllowRimLightControl)
                {
                    targetControl |= VRLightControlType.RimLight;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.RimLight, Localization.S("label.rim_light"), "RimLight", ParameterName_RimLight, parameters.InitialRimLightControlValue, Icons.Emission, defaultAnimation)); // Reused Emission Icon
                }
                if (parameters.AllowMatCapControl)
                {
                    targetControl |= VRLightControlType.MatCap;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.MatCap, Localization.S("label.matcap"), "MatCap", ParameterName_MatCap, parameters.InitialMatCapControlValue, Icons.Color, defaultAnimation)); // Reused Color Icon
                }
                if (parameters.AllowOutlineControl)
                {
                    targetControl |= VRLightControlType.Outline;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Outline, Localization.S("label.outline"), "Outline", ParameterName_Outline, parameters.InitialOutlineControlValue, Icons.Settings, defaultAnimation)); // Use Settings Icon
                }
                if (parameters.AllowLocalLightControl)
                {
                    targetControl |= VRLightControlType.LocalLight;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.LocalLight, Localization.S("label.local_light"), "LocalLight", ParameterName_LocalLight, parameters.InitialLocalLightControlValue, Icons.Light, defaultAnimation)); // Reused Light Icon
                }
                if (parameters.AllowBacklightControl)
                {
                    targetControl |= VRLightControlType.Backlight;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.Backlight, Localization.S("label.backlight"), "Backlight", ParameterName_Backlight, parameters.InitialBacklightControlValue, Icons.Emission, defaultAnimation)); // Use Emission Icon
                }
                if (parameters.AllowShadowBorderControl)
                {
                    targetControl |= VRLightControlType.ShadowBorder;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.ShadowBorder, Localization.S("label.shadow_border"), "ShadowBorder", ParameterName_ShadowBorder, parameters.InitialShadowBorderControlValue, Icons.Light_Min, defaultAnimation)); // Use Light_Min Icon
                }
                if (parameters.AllowShadowBlurControl)
                {
                    targetControl |= VRLightControlType.ShadowBlur;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.ShadowBlur, Localization.S("label.shadow_blur"), "ShadowBlur", ParameterName_ShadowBlur, parameters.InitialShadowBlurControlValue, Icons.Light_Min, defaultAnimation)); // Use Light_Min Icon
                }
                if (parameters.AllowMainColorCorrection)
                {
                    targetControl |= VRLightControlType.MainColorCorrection;
                    controls.Add(ControlAnimationContainer.Create(VRLightControlType.MainColorCorrection, Localization.S("label.main_color_correction"), "MainColor", ParameterName_MainColorCorrection, parameters.InitialMainColorCorrectionControlValue, Icons.Color, defaultAnimation)); // Use Color Icon
                }


                Controls = controls.ToArray();

                TargetControl = targetControl;

                TargetRenderers = new HashSet<Renderer>();

                AddParameter(new ParameterConfig() { nameOrPrefix = ParameterName_Toggle, defaultValue = parameters.IsDefaultUse ? 1 : 0, syncType = ParameterSyncType.Bool });

                foreach (ref readonly var container in Controls.AsSpan())
                {
                    if (TargetControl.HasFlag(container.ControlType))
                    {
                        AddParameter(new ParameterConfig() { nameOrPrefix = container.ParameterName, defaultValue = container.DefaultValue, syncType = ParameterSyncType.Float });
                    }
                }

                _initialized = true;
            }

            public void AddParameter(ParameterConfig parameterConfig) => AvatarParameters.Add(parameterConfig);
        }
    }
}