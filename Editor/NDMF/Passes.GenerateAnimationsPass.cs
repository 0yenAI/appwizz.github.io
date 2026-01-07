using System;
using System.Linq;
using gomoru.su;
using nadena.dev.modular_avatar.core;
using nadena.dev.ndmf;
using nadena.dev.ndmf.util;
using UnityEditor.Animations;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace pm.booth.appwizz.vrlight
{
    partial class Passes
    {
        internal sealed class GenerateAnimationsPass : VRLightBasePass<GenerateAnimationsPass>
        {
            protected override void Execute(BuildContext context, Session session, VRLightObjectCache cache) => Run(context.AvatarRootObject, session, cache);

            internal static void Run(GameObject avatarRoot, Session session, VRLightObjectCache cache)
            {
                try
                {
                    ReadOnlySpan<ControlAnimationContainer> animationContainers = session.Controls;
                    var parameters = session.Parameters;

                    // Local Light Generation Logic
                    if (parameters.AllowLocalLightControl)
                    {
                        var animator = avatarRoot.GetComponent<Animator>();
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
                            targetBone = avatarRoot.transform;

                        var lightObj = new GameObject("VRLight Local");
                        lightObj.transform.SetParent(targetBone, false);
                        
                        // Adjust position based on bone type
                        if (targetBone == avatarRoot.transform)
                        {
                            lightObj.transform.localPosition = new Vector3(0, 1.6f, 0.5f);
                        }
                        else
                        {
                            // Moved further away to reduce specular highlights (oil-skin effect)
                            lightObj.transform.localPosition = new Vector3(0, 0.1f, 0.4f); 
                        }
                        
                        var light = lightObj.AddComponent<Light>();
                        light.type = LightType.Point;
                        light.range = 0.8f; // Increased range for softer falloff
                        light.intensity = 0; 
                        light.renderMode = LightRenderMode.ForcePixel; 
    
                        var lightPath = lightObj.AvatarRootPath();

                        foreach (ref readonly var container in animationContainers)
                        {
                            if (container.ControlType == VRLightControlType.LocalLight)
                            {
                                container.Default.SetCurve(lightPath, typeof(Light), "m_Intensity", Utils.Animation.Constant(0));
                                container.Control.SetCurve(lightPath, typeof(Light), "m_Intensity", Utils.Animation.Linear(0, 1.0f));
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
                            if (AnimationUtility.GetCurveBindings(container.Control).Length == 0 &&
                                AnimationUtility.GetObjectReferenceCurveBindings(container.Control).Length == 0)
                            {
                                // Instead of removing the control (which hides the menu), we add a dummy animation.
                                // This ensures the menu item appears even if unsupported, matching user expectations,
                                // while preventing the "Sequence contains no elements" crash.
                                container.Control.SetCurve("", typeof(Transform), "m_LocalScale.x", Utils.Animation.Constant(1));
                            }

                            container.AddTo(cache);
                            var puppet = animationTree.AddRadialPuppet(container.AnimationName);
                            puppet.ParameterName = container.ParameterName;
                            puppet.Animation = container.Control;
                        }
                    }
                }
                catch (Exception e)
                {
                    Debug.LogError($"[VRLight] GenerateAnimationsPass Failed: {e.Message}\n{e.StackTrace}");
                    throw;
                }
            }
        }
    }
}
