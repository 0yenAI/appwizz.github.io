using nadena.dev.ndmf.util;
using UnityEditor;
using UnityEngine;

namespace pm.booth.appwizz.vrlight
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(VRLightSettings))]
    internal sealed class VRLightSettingsEditor : Editor
    {
        // .. (Properties omitted for brevity, logic remains same)
        private SerializedProperty IsDefaultUse;
        private SerializedProperty IsValueSave;
        private SerializedProperty OverwriteDefaultLightMinMax;
        private SerializedProperty DefaultLightValue;
        private SerializedProperty DefaultMinLightValue;
        private SerializedProperty DefaultMaxLightValue;
        private SerializedProperty MaxLightValue;
        private SerializedProperty MinLightValue;
        private SerializedProperty TargetShaders;
        
        private SerializedProperty AllowColorTempControl;
        private SerializedProperty AllowSaturationControl;
        private SerializedProperty AllowHueControl;
        private SerializedProperty AllowValueControl;
        private SerializedProperty AllowGammaControl;
        private SerializedProperty AllowMonochromeControl;
        private SerializedProperty AllowUnlitControl;
        private SerializedProperty AllowEmissionControl;
        private SerializedProperty AllowShadowEnvControl;
        private SerializedProperty AllowVertexLightControl;
        private SerializedProperty AllowDistanceFadeControl;
        private SerializedProperty AllowLightDirectionControl;

        private SerializedProperty AllowRimLightControl;
        private SerializedProperty AllowMatCapControl;
        private SerializedProperty AllowOutlineControl;
        private SerializedProperty AllowLocalLightControl;
        private SerializedProperty AllowBacklightControl;
        private SerializedProperty AllowShadowBorderControl;
        private SerializedProperty AllowShadowBlurControl;
        private SerializedProperty AllowMainColorCorrection;
        
        private SerializedProperty InitialTempControlValue;
        private SerializedProperty InitialSaturationControlValue;
        private SerializedProperty InitialHueControlValue;
        private SerializedProperty InitialValueControlValue;
        private SerializedProperty InitialGammaControlValue;
        private SerializedProperty InitialMonochromeControlValue;
        private SerializedProperty InitialUnlitControlValue;
        private SerializedProperty InitialShadowEnvControlValue;
        private SerializedProperty InitialVertexLightControlValue;
        private SerializedProperty InitialDistanceFadeControlValue;
        private SerializedProperty InitialLightDirectionControlValue;
        
        private SerializedProperty InitialRimLightControlValue;
        private SerializedProperty InitialMatCapControlValue;
        private SerializedProperty InitialOutlineControlValue;
        private SerializedProperty InitialLocalLightControlValue;
        private SerializedProperty InitialBacklightControlValue;
        private SerializedProperty InitialShadowBorderControlValue;
        private SerializedProperty InitialShadowBlurControlValue;
        private SerializedProperty InitialMainColorCorrectionControlValue;

        private SerializedProperty AddResetButton;
        private SerializedProperty IsGroupingAdditionalControls;
        private SerializedProperty IsSeparateLightControl;
        private SerializedProperty Excludes;
        private SerializedProperty WriteDefaults;

        private static bool _isOptionFoldoutOpen = true;
        private static bool _isCepareteInitValFoldoutOpen = false;

        internal bool IsWindowMode = false;

        private bool ApplySettingToAvatar = false;
        private bool ApplySettingToProject = false;

        private void OnEnable()
        {
            var parameters = serializedObject.FindProperty(nameof(VRLightSettings.Parameters));
            IsDefaultUse = parameters.FindPropertyRelative(nameof(VRLightParameters.IsDefaultUse));
            IsValueSave = parameters.FindPropertyRelative(nameof(VRLightParameters.IsValueSave));
            OverwriteDefaultLightMinMax = parameters.FindPropertyRelative(nameof(VRLightParameters.OverwriteDefaultLightMinMax));
            DefaultLightValue = parameters.FindPropertyRelative(nameof(VRLightParameters.DefaultLightValue));
            DefaultMinLightValue = parameters.FindPropertyRelative(nameof(VRLightParameters.DefaultMinLightValue));
            DefaultMaxLightValue = parameters.FindPropertyRelative(nameof(VRLightParameters.DefaultMaxLightValue));
            MaxLightValue = parameters.FindPropertyRelative(nameof(VRLightParameters.MaxLightValue));
            MinLightValue = parameters.FindPropertyRelative(nameof(VRLightParameters.MinLightValue));
            TargetShaders = parameters.FindPropertyRelative(nameof(VRLightParameters.TargetShaders));
            
            AllowColorTempControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowColorTempControl));
            AllowSaturationControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowSaturationControl));
            AllowHueControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowHueControl));
            AllowValueControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowValueControl));
            AllowGammaControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowGammaControl));
            AllowMonochromeControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowMonochromeControl));
            AllowUnlitControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowUnlitControl));
            AllowEmissionControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowEmissionControl));
            AllowShadowEnvControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowShadowEnvControl));
            AllowVertexLightControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowVertexLightControl));
            AllowDistanceFadeControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowDistanceFadeControl));
            AllowLightDirectionControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowLightDirectionControl));
            
            AllowRimLightControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowRimLightControl));
            AllowMatCapControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowMatCapControl));
            AllowOutlineControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowOutlineControl));
            AllowLocalLightControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowLocalLightControl));
            AllowBacklightControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowBacklightControl));
            AllowShadowBorderControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowShadowBorderControl));
            AllowShadowBlurControl = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowShadowBlurControl));
            AllowMainColorCorrection = parameters.FindPropertyRelative(nameof(VRLightParameters.AllowMainColorCorrection));

            InitialTempControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialTempControlValue));
            InitialSaturationControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialSaturationControlValue));
            InitialHueControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialHueControlValue));
            InitialValueControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialValueControlValue));
            InitialGammaControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialGammaControlValue));
            InitialMonochromeControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialMonochromeControlValue));
            InitialUnlitControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialUnlitControlValue));
            InitialShadowEnvControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialShadowEnvControlValue));
            InitialVertexLightControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialVertexLightControlValue));
            InitialDistanceFadeControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialDistanceFadeControlValue));
            InitialLightDirectionControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialLightDirectionControlValue));
            
            InitialRimLightControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialRimLightControlValue));
            InitialMatCapControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialMatCapControlValue));
            InitialOutlineControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialOutlineControlValue));
            InitialLocalLightControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialLocalLightControlValue));
            InitialBacklightControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialBacklightControlValue));
            InitialShadowBorderControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialShadowBorderControlValue));
            InitialShadowBlurControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialShadowBlurControlValue));
            InitialMainColorCorrectionControlValue = parameters.FindPropertyRelative(nameof(VRLightParameters.InitialMainColorCorrectionControlValue));

            AddResetButton = parameters.FindPropertyRelative(nameof(VRLightParameters.AddResetButton));
            IsSeparateLightControl = parameters.FindPropertyRelative(nameof(VRLightParameters.IsSeparateLightControl));
            IsGroupingAdditionalControls = parameters.FindPropertyRelative(nameof(VRLightParameters.IsGroupingAdditionalControls));
            Excludes = serializedObject.FindProperty(nameof(VRLightSettings.Excludes));
            WriteDefaults = serializedObject.FindProperty(nameof(VRLightSettings.WriteDefaults));
        }

        public override void OnInspectorGUI()
        {
            if (!VRLightActivationWindow.IsActivated())
            {
                EditorGUILayout.HelpBox("VRLight is not activated. Please restart Unity or check the activation window.", MessageType.Error);
                if (GUILayout.Button("Open Activation Window"))
                {
                    VRLightActivationWindow.Open();
                }
                return;
            }

            GUIStyle boldLabel = new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Bold, fontSize = 15};
            
            if (!IsWindowMode)
            {
                Utils.ShowVersionInfo();
                Utils.ShowDocumentLink();
                // Show Localization UI here for visibility
                EditorGUILayout.Separator();
                Localization.ShowLocalizationUI();
                EditorGUILayout.Separator();
            }

            serializedObject.Update();
            EditorGUI.BeginChangeCheck();

            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.LabelField(Localization.S("label.category.general_settings"), boldLabel);
                    EditorGUILayout.Space(5);
                    
                    if (GUILayout.Button(Localization.S("label.apply_recommended")))
                    {
                        ApplyRecommendedSettings();
                    }
                    EditorGUILayout.Space(5);
            
                    EditorGUILayout.PropertyField(IsDefaultUse, Localization.G("label.use_default", "tip.use_default"));
                    EditorGUILayout.PropertyField(IsValueSave, Localization.G("label.save_value", "tip.save_value"));
                }

                // .. (Rest of GUI code remains unchanged)
                using (new EditorGUILayout.VerticalScope(GUI.skin.box))
                {
                    EditorGUILayout.LabelField(Localization.S("category.save_settings"), boldLabel);
                    EditorGUILayout.Space(5);
                    
                    var settings = target as VRLightSettings;
                    var parameter = settings?.Parameters;
                    EditorGUI.BeginDisabledGroup(parameter == null || PrefabUtility.IsPartOfAnyPrefab(target) == false);

                    ApplySettingToAvatar = GUILayout.Button(Localization.S("label.apply_settings_avatar"), EditorStyles.miniButton);
                    if (ApplySettingToAvatar)
                    {
                        VRLightPrefab.SavePrefabSetting(serializedObject);
                    }
                    ApplySettingToProject = GUILayout.Button(Localization.S("label.apply_settings_project"), EditorStyles.miniButton);
                    if (ApplySettingToProject)
                    {
                        if (EditorUtility.DisplayDialog(Localization.S("Window.info.global_settings.save"), Localization.S("Window.info.global_settings.save_message"), Localization.S("Window.info.choice.apply_save"), Localization.S("Window.info.cancel")))
                        {
                            VRLightPrefab.SavePrefabSettingAsGlobal(serializedObject, parameter);
                        }
                    }
                    
                    EditorGUI.EndDisabledGroup();
                }
            }
            EditorGUILayout.Space(10);
            EditorGUILayout.PropertyField(IsSeparateLightControl, Localization.G("label.separate_light_control"));
            EditorGUILayout.PropertyField(MaxLightValue, Localization.G("label.light_max", "tip.light_max"));
            EditorGUILayout.PropertyField(MinLightValue, Localization.G("label.light_min", "tip.light_min"));
            EditorGUI.BeginDisabledGroup(IsSeparateLightControl.boolValue == true);
            EditorGUILayout.PropertyField(DefaultLightValue, Localization.G("label.light_default", "tip.light_default"));
            EditorGUI.EndDisabledGroup();
            
            EditorGUI.BeginDisabledGroup(IsSeparateLightControl.boolValue == false);
            _isCepareteInitValFoldoutOpen = EditorGUILayout.Foldout(_isCepareteInitValFoldoutOpen,
                Localization.G("label.separate_light_control_init_val"));
            if (_isCepareteInitValFoldoutOpen)
            {
                EditorGUILayout.PropertyField(DefaultMaxLightValue, Localization.G("label.light_max_default"));
                EditorGUILayout.PropertyField(DefaultMinLightValue, Localization.G("label.light_min_default"));
            }
            EditorGUI.EndDisabledGroup();
            
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField(Localization.S("label.category.additional_settings"), boldLabel);
            
            using (new EditorGUILayout.HorizontalScope())
            {
                using (new EditorGUILayout.VerticalScope())
                {
                    EditorGUILayout.Space(5);
                    EditorGUILayout.PropertyField(AllowColorTempControl, Localization.G("label.color_temp"));
                    EditorGUILayout.PropertyField(AllowHueControl, Localization.G("label.hue"));
                    EditorGUILayout.PropertyField(AllowSaturationControl, Localization.G("label.saturation"));
                    EditorGUILayout.PropertyField(AllowValueControl, Localization.G("label.value"));
                    EditorGUILayout.PropertyField(AllowGammaControl, Localization.G("label.gamma"));
                    EditorGUILayout.PropertyField(AllowMonochromeControl, Localization.G("label.monochrome"));
                    EditorGUILayout.PropertyField(AllowUnlitControl, Localization.G("label.unlit"));
                    EditorGUILayout.PropertyField(AllowEmissionControl, Localization.G("label.emission"));
                    EditorGUILayout.PropertyField(AllowShadowEnvControl, Localization.G("label.shadow_env"));
                    EditorGUILayout.PropertyField(AllowVertexLightControl, Localization.G("label.vertex_light"));
                    EditorGUILayout.PropertyField(AllowDistanceFadeControl, Localization.G("label.distance_fade"));
                    EditorGUILayout.PropertyField(AllowLightDirectionControl, Localization.G("label.light_direction"));
                    
                    EditorGUILayout.Space(5);
                    EditorGUILayout.LabelField(Localization.S("New Features"), boldLabel);
                    EditorGUILayout.PropertyField(AllowRimLightControl, Localization.G("label.rim_light"));
                    EditorGUILayout.PropertyField(AllowMatCapControl, Localization.G("label.matcap"));
                    EditorGUILayout.PropertyField(AllowOutlineControl, Localization.G("label.outline"));
                    EditorGUILayout.PropertyField(AllowLocalLightControl, Localization.G("label.local_light"));
                    EditorGUILayout.PropertyField(AllowBacklightControl, Localization.G("label.backlight"));
                    EditorGUILayout.PropertyField(AllowShadowBorderControl, Localization.G("label.shadow_border"));
                    EditorGUILayout.PropertyField(AllowShadowBlurControl, Localization.G("label.shadow_blur"));
                    EditorGUILayout.PropertyField(AllowMainColorCorrection, Localization.G("label.main_color_correction"));

                    EditorGUILayout.Space(5);
                    EditorGUILayout.PropertyField(AddResetButton, Localization.G("label.allow_reset"));
                    EditorGUILayout.PropertyField(IsGroupingAdditionalControls, Localization.G("label.grouping_additional_controls"));
                }

                using (new EditorGUILayout.VerticalScope(GUI.skin.box))
                {
                    EditorGUILayout.LabelField(Localization.G("info.initial_val"));
                    DrawInitialValueField(Localization.G("label.color_temp"), InitialTempControlValue, AllowColorTempControl);
                    DrawInitialValueField(Localization.G("label.hue"), InitialHueControlValue, AllowHueControl);
                    DrawInitialValueField(Localization.G("label.saturation"), InitialSaturationControlValue, AllowSaturationControl);
                    DrawInitialValueField(Localization.G("label.value"), InitialValueControlValue, AllowValueControl);
                    DrawInitialValueField(Localization.G("label.gamma"), InitialGammaControlValue, AllowGammaControl);
                    DrawInitialValueField(Localization.G("label.monochrome"), InitialMonochromeControlValue, AllowMonochromeControl);
                    DrawInitialValueField(Localization.G("label.unlit"), InitialUnlitControlValue, AllowUnlitControl);
                    DrawInitialValueField(Localization.G("label.shadow_env"), InitialShadowEnvControlValue, AllowShadowEnvControl);
                    DrawInitialValueField(Localization.G("label.vertex_light"), InitialVertexLightControlValue, AllowVertexLightControl);
                    DrawInitialValueField(Localization.G("label.distance_fade"), InitialDistanceFadeControlValue, AllowDistanceFadeControl);
                    DrawInitialValueField(Localization.G("label.light_direction"), InitialLightDirectionControlValue, AllowLightDirectionControl);
                    
                    DrawInitialValueField(Localization.G("label.rim_light"), InitialRimLightControlValue, AllowRimLightControl);
                    DrawInitialValueField(Localization.G("label.matcap"), InitialMatCapControlValue, AllowMatCapControl);
                    DrawInitialValueField(Localization.G("label.outline"), InitialOutlineControlValue, AllowOutlineControl);
                    DrawInitialValueField(Localization.G("label.local_light"), InitialLocalLightControlValue, AllowLocalLightControl);
                    DrawInitialValueField(Localization.G("label.backlight"), InitialBacklightControlValue, AllowBacklightControl);
                    DrawInitialValueField(Localization.G("label.shadow_border"), InitialShadowBorderControlValue, AllowShadowBorderControl);
                    DrawInitialValueField(Localization.G("label.shadow_blur"), InitialShadowBlurControlValue, AllowShadowBlurControl);
                    DrawInitialValueField(Localization.G("label.main_color_correction"), InitialMainColorCorrectionControlValue, AllowMainColorCorrection);
                }
            }

            EditorGUILayout.Space(10);
            using (var group = new Utils.FoldoutHeaderGroupScope(ref _isOptionFoldoutOpen, Localization.G("category.select_option")))
            {
                if (group.IsOpen)
                {
                    EditorGUILayout.PropertyField(OverwriteDefaultLightMinMax, Localization.G("label.override_min_max"));
                    EditorGUILayout.PropertyField(TargetShaders, Localization.G("label.target_shader"));
                    WriteDefaults.intValue = EditorGUILayout.Popup(Utils.Label("Write Defaults"), WriteDefaults.intValue, new[] { Localization.S("label.match_avatar"), "OFF", "ON" });
                    EditorGUILayout.PropertyField(Excludes, Localization.G("label.excludes"));
                }
            }

            if (EditorGUI.EndChangeCheck())
            {
                serializedObject.ApplyModifiedProperties();
            }
        }

        private void ApplyRecommendedSettings()
        {
            AllowColorTempControl.boolValue = true;
            AllowLightDirectionControl.boolValue = true;
            AllowShadowEnvControl.boolValue = true;
            AllowVertexLightControl.boolValue = true;
            AllowUnlitControl.boolValue = true; // Often useful
            AllowLocalLightControl.boolValue = true; // Useful for dark worlds
            
            IsDefaultUse.boolValue = true; // Enable by default for instant effect
        }

        private void DrawInitialValueField(GUIContent label, SerializedProperty property, SerializedProperty allowProperty)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.Space(10);
                EditorGUILayout.LabelField(label, GUILayout.MaxWidth(100.0f), GUILayout.ExpandWidth(false));
                EditorGUI.BeginDisabledGroup(allowProperty.boolValue == false);
                EditorGUILayout.PropertyField(property, GUIContent.none);
                EditorGUI.EndDisabledGroup();
            }

                if (allowProperty.boolValue)
                {
                   var settings = target as VRLightSettings;
                   if (settings != null)
                   {
                       bool supported = false;
                       // Simple heuristic: Mapping property names to feature flags
                       // This requires access to shader info which might be static
                       // A full check is complex, let's just check for lilToon common props if it's a new feature
                       
                       string requiredProperty = "";
                       if (label.text == Localization.G("label.backlight").text) requiredProperty = ShaderInfo.LilToon._BacklightStrength;
                       else if (label.text == Localization.G("label.shadow_border").text) requiredProperty = ShaderInfo.LilToon._ShadowBorder;
                       else if (label.text == Localization.G("label.shadow_blur").text) requiredProperty = ShaderInfo.LilToon._ShadowBlur;
                       else if (label.text == Localization.G("label.rim_light").text) requiredProperty = ShaderInfo.LilToon._RimLightStrength;
                       else if (label.text == Localization.G("label.outline").text) requiredProperty = ShaderInfo.LilToon._OutlineWidth;
                       else if (label.text == Localization.G("label.matcap").text) requiredProperty = ShaderInfo.LilToon._MatCapStrength;
                       else if (label.text == Localization.G("label.main_color_correction").text) requiredProperty = ShaderInfo.LilToon._BacklightMainStrength;

                       if (!string.IsNullOrEmpty(requiredProperty))
                       {
                           var renderers = settings.GetComponentsInChildren<Renderer>(true);
                           foreach (var r in renderers)
                           {
                               foreach (var m in r.sharedMaterials)
                               {
                                   if (m != null && m.HasProperty(requiredProperty))
                                   {
                                       supported = true;
                                       goto EndCheck;
                                   }
                               }
                           }
                           EndCheck:
                           if (!supported)
                           {
                               EditorGUILayout.HelpBox(Localization.S("warn.feature_not_supported"), MessageType.Warning);
                           }
                       }
                   }
                }
        }
    }
}
