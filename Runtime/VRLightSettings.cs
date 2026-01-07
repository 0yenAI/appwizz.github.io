using System.Collections.Generic;
using UnityEngine;
using VRC.SDKBase;

namespace pm.booth.appwizz.vrlight
{
    [DisallowMultipleComponent]
    [AddComponentMenu("Modular Avatar/VRLight")]
    public sealed class VRLightSettings : MonoBehaviour, IEditorOnly, ISerializationCallbackReceiver
    {
        public VRLightParameters Parameters = new VRLightParameters();

#if UNITY_2022_1_OR_NEWER
        [NonReorderable]
#endif
        public List<UnityEngine.Object> Excludes = new List<UnityEngine.Object>();
        public WriteDefaultsSetting WriteDefaults;

#pragma warning disable CS0612
        public void OnAfterDeserialize()
        {
            if (Parameters.TargetShader != 0)
            {
                Debug.Log($"Convert new TargetShader selecting.");
                RuntimeShaderInfo.FromBitMask(ref Parameters.TargetShaders, Parameters.TargetShader);
                Parameters.TargetShader = 0;
            }
        }
#pragma warning restore CS0612

        public void OnBeforeSerialize()
        {
            // nop..
        }
    }
}