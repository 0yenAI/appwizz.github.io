using System;
using System.Linq;
using gomoru.su;
using nadena.dev.modular_avatar.core;
using nadena.dev.ndmf;
using nadena.dev.ndmf.util;
using UnityEditor.Animations;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace io.github.azukimochi
{
    partial class Passes
    {
        internal sealed class GenerateAnimationsPass : LightLimitChangerBasePass<GenerateAnimationsPass>
        {
            protected override void Execute(BuildContext context, Session session, LightLimitChangerObjectCache cache) => Run(context, session, cache);

            internal static void Run(BuildContext context, Session session, LightLimitChangerObjectCache cache)
            {
                ReadOnlySpan<ControlAnimationContainer> animationContainers = session.Controls;
                var parameters = session.Parameters;

                // Local Light Generation Logic
                if (parameters.AllowLocalLightControl)
                {
                    var animator = context.AvatarRootObject.GetComponent<Animator>();
                    Transform targetBone = null;

                    if (animator != null)
                    {
                        if (animator.isHuman)
                        {
                            targetBone = animator.GetBoneTransform(HumanBodyBones.Head) ??
                                         animator.GetBoneTransform(HumanBodyBones.Neck) ??
                                         animator.GetBoneTransform(HumanBodyBones.Chest) ??
                                         animator.GetBoneTransform(HumanBodyBones.Spine) ??
                                         animator.GetBoneTransform(HumanBodyBones.Hips);
                        }
                    }

                    if (targetBone == null) 
                        targetBone = context.AvatarRootObject.transform;

                    var lightObj = new GameObject("VR-Light Local").AddTo(cache);
                    lightObj.transform.SetParent(targetBone, false);
                    
                    // Adjust position based on bone type
                    // If Head/Neck, offset slightly forward. If Root/Hips (fallback), move up.
                    if (targetBone == context.AvatarRootObject.transform)
                    {
                        lightObj.transform.localPosition = new Vector3(0, 1.6f, 0.3f); // Approximate head height
                    }
                    else
                    {
                        // Slight offset forward and up to light up face
                        lightObj.transform.localPosition = new Vector3(0, 0.1f, 0.2f); 
                    }
                    
                    var light = lightObj.AddComponent<Light>();
                    light.type = LightType.Point;
                    light.range = 0.5f;
                    light.intensity = 0; // Default off
                    light.renderMode = LightRenderMode.ForcePixel; // Ensure it affects the face

                    var lightPath = lightObj.AvatarRootPath();

                    foreach (ref readonly var container in animationContainers)
                    {
                        if (container.ControlType == LightLimitControlType.LocalLight)
                        {
                            // Default: Intensity 0
                            container.Default.SetCurve(lightPath, typeof(Light), "m_Intensity", Utils.Animation.Constant(0));
                            
                            // Control: Intensity 0 -> 1.5 (Subjective brightness)
                            container.Control.SetCurve(lightPath, typeof(Light), "m_Intensity", Utils.Animation.Linear(0, 1.5f));
                        }
                    }
                }

                foreach (var renderer in session.TargetRenderers)
                {
                    if (session.Excludes.Contains(renderer.gameObject))
                    {
                        continue;
                    }

                    var relativePath = renderer.AvatarRootPath();
                    var type = renderer.GetType();
                    var materials = renderer.sharedMaterials;
                    if (materials == null)
                        materials = Array.Empty<Material>();

                    foreach (var x in ShaderInfo.RegisteredShaderInfos)
                    {
                        if (!parameters.TargetShaders.Contains(x.Name))
                            continue;

                        var min = parameters.MinLightValue;
                        var max = parameters.MaxLightValue;

                        float defaultMinLight, defaultMaxLight, defaultMonochromeLighting, defaultMonochromeAdditiveLighting;
                        if (!parameters.OverwriteDefaultLightMinMax && 
                            renderer.sharedMaterial is Material mat &&
                            x.IsTargetShader(mat?.shader) && 
                            x.TryGetLightMinMaxValue(mat, out defaultMinLight, out defaultMaxLight) &&
                            x.TryGetMonochromeValue(mat, out defaultMonochromeLighting, out defaultMonochromeAdditiveLighting))
                        {
                            // OverwriteDefaultLightMinMax disabled.
                        }
                        else
                        {
                            defaultMonochromeLighting = parameters.DefaultMonochromeLightingValue;
                            defaultMonochromeAdditiveLighting = parameters.DefaultMonochromeAdditiveLightingValue;

                            if (parameters.IsSeparateLightControl)
                            {
                                defaultMinLight = (parameters.MaxLightValue - parameters.MinLightValue) * 
                                    parameters.DefaultMinLightValue + parameters.MinLightValue;
                                defaultMaxLight = (parameters.MaxLightValue - parameters.MinLightValue) * 
                                    parameters.DefaultMaxLightValue + parameters.MinLightValue;
                            }
                            else
                            {
                                defaultMinLight = parameters.MinLightValue;
                                defaultMaxLight = parameters.MaxLightValue;
                            }
                        }

                        var param = new ControlAnimationParameters(relativePath, type, min, max, defaultMinLight, defaultMaxLight, defaultMonochromeLighting, defaultMonochromeAdditiveLighting, materials);
                        foreach (ref readonly var container in animationContainers)
                        {
                            x.SetControlAnimation(container, param);
                        }
                    }
                }

                
                var toggleTree = session.DirectBlendTree.AddAndGate("Enable");
                toggleTree.OFF = session.Controls[0].Default;
                toggleTree.Parameters = new[] { ParameterName_Toggle };
                var animationTree = toggleTree.AddDirectBlendTree(DirectBlendTree.Target.ON, "Animation");

                foreach (ref readonly var container in animationContainers)
                {
                    if (session.TargetControl.HasFlag(container.ControlType))
                    {
                        container.AddTo(cache);
                        var puppet = animationTree.AddRadialPuppet(container.AnimationName);
                        puppet.ParameterName = container.ParameterName;
                        puppet.Animation = container.Control;
                    }
                }
            }
        }
    }
}
