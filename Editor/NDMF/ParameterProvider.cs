using System.Collections.Generic;
using System.Collections.Immutable;
using nadena.dev.ndmf;
using UnityEngine;

namespace pm.booth.appwizz.vrlight
{
    [ParameterProviderFor(typeof(VRLightSettings))]
    internal sealed class ParameterProvider : IParameterProvider
    {
        private VRLightSettings instance;

        public ParameterProvider(VRLightSettings instance) => this.instance = instance;

        public IEnumerable<ProvidedParameter> GetSuppliedParameters(BuildContext context = null)
        {
            if (instance == null)
                yield break;

            var parameters = instance.Parameters;

            yield return Parameter<bool>(Passes.ParameterName_Toggle);

            if (!parameters.IsSeparateLightControl)
            {
                yield return Parameter<float>(Passes.ParameterName_Value);
            }
            else
            {
                yield return Parameter<float>(Passes.ParameterName_Min);
                yield return Parameter<float>(Passes.ParameterName_Max);
            }

            if (parameters.AllowColorTempControl)
                yield return Parameter<float>(Passes.ParameterName_ColorTemp);

            if (parameters.AllowSaturationControl)
                yield return Parameter<float>(Passes.ParameterName_Saturation);

            if (parameters.AllowMonochromeControl)
                yield return Parameter<float>(Passes.ParameterName_Monochrome);

            if (parameters.AllowUnlitControl)
                yield return Parameter<float>(Passes.ParameterName_Unlit);

            if (parameters.AllowEmissionControl)
                yield return Parameter<float>(Passes.ParameterName_Emission);

            if (parameters.AllowHueControl)
                yield return Parameter<float>(Passes.ParameterName_Hue);
            if (parameters.AllowValueControl)
                yield return Parameter<float>(Passes.ParameterName_Brightness);
            if (parameters.AllowGammaControl)
                yield return Parameter<float>(Passes.ParameterName_Gamma);
            if (parameters.AllowShadowEnvControl)
                yield return Parameter<float>(Passes.ParameterName_ShadowEnv);
            if (parameters.AllowVertexLightControl)
                yield return Parameter<float>(Passes.ParameterName_VertexLight);
            if (parameters.AllowDistanceFadeControl)
                yield return Parameter<float>(Passes.ParameterName_DistanceFade);
            if (parameters.AllowLightDirectionControl)
                yield return Parameter<float>(Passes.ParameterName_LightDirection);

            // New Features
            if (parameters.AllowRimLightControl)
                yield return Parameter<float>(Passes.ParameterName_RimLight);
            if (parameters.AllowMatCapControl)
                yield return Parameter<float>(Passes.ParameterName_MatCap);
            if (parameters.AllowOutlineControl)
                yield return Parameter<float>(Passes.ParameterName_Outline);
            if (parameters.AllowLocalLightControl)
                yield return Parameter<float>(Passes.ParameterName_LocalLight);
            if (parameters.AllowBacklightControl)
                yield return Parameter<float>(Passes.ParameterName_Backlight);
            if (parameters.AllowShadowBorderControl)
                yield return Parameter<float>(Passes.ParameterName_ShadowBorder);
            if (parameters.AllowShadowBlurControl)
                yield return Parameter<float>(Passes.ParameterName_ShadowBlur);
            if (parameters.AllowMainColorCorrection)
                yield return Parameter<float>(Passes.ParameterName_MainColorCorrection);
        }

        private ProvidedParameter Parameter<T>(string name, bool sync = true, ParameterNamespace @namespace = ParameterNamespace.Animator) 
            => Parameter(name, sync, @namespace, typeof(T) == typeof(int) ? AnimatorControllerParameterType.Int : typeof(T) == typeof(float) ? AnimatorControllerParameterType.Float : typeof(T) == typeof(bool) ? AnimatorControllerParameterType.Bool : default);

        private ProvidedParameter Parameter(string name, bool sync = true, ParameterNamespace @namespace = ParameterNamespace.Animator, AnimatorControllerParameterType? type = null)
            => new ProvidedParameter(name, @namespace, instance, PluginDefinition.Instance, type)
            {
                WantSynced = sync,
            };

        public void RemapParameters(ref ImmutableDictionary<(ParameterNamespace, string), ParameterMapping> nameMap, BuildContext context = null)
        {

        }
    }
}
