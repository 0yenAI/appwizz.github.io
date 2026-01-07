using nadena.dev.ndmf;
using UnityEngine;

[assembly: ExportsPlugin(typeof(pm.booth.appwizz.vrlight.PluginDefinition))]

namespace pm.booth.appwizz.vrlight
{
    internal sealed class PluginDefinition : Plugin<PluginDefinition>
    {
        public override string QualifiedName => "pm.booth.appwizz.vrlight";
        
        public override string DisplayName => "VRLight";

        private const string ModularAvatarQualifiedName = "nadena.dev.modular-avatar";

        public override Color? ThemeColor => new Color(0.0f, 0.2f, 0.8f);

        protected override void Configure()
        {
            var sequence =
                InPhase(BuildPhase.Transforming)
                .BeforePlugin(ModularAvatarQualifiedName);

            Passes.RunningPasses(sequence);
        }
    }

}