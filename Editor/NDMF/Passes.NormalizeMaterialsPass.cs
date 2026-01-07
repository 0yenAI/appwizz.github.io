using System.Linq;
using nadena.dev.ndmf;
using UnityEngine;

namespace pm.booth.appwizz.vrlight
{
    partial class Passes
    {
        internal sealed class NormalizeMaterialsPass : VRLightBasePass<NormalizeMaterialsPass>
        {
            protected override void Execute(BuildContext context, Session session, VRLightObjectCache cache)
            {
                if (!session.Parameters.AllowColorTempControl && !session.Parameters.AllowSaturationControl)
                    return;

                //Report ColorTempCont or SaturationCnt information in NDMF error reporting  

                IError error = new ErrorMessage("NDMF.info.useColorTemporSaturation", "NDMF.hint.useColorTemporSaturation", ErrorSeverity.Information);
                ErrorReport.ReportError(error);
                
                foreach (var material in cache.MappedObjects.Select(x => x as Material).Where(x => x != null).ToArray())
                {
                    if (ShaderInfo.TryGetShaderInfo(material, out var shaderInfo))
                    {
                        shaderInfo.TryNormalizeMaterial(material, cache);
                    }
                }
            }
        }
    }
}
