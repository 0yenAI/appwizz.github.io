using nadena.dev.ndmf.util;
using UnityEditor;
using UnityEngine;

namespace io.github.azukimochi
{
    [CanEditMultipleObjects]
    [CustomEditor(typeof(LightLimitChangerSettings))]
    internal sealed class LightLimitChangerSettingsEditor : Editor
    {
        private SerializedProperty IsDefaultUse;
        private SerializedProperty IsValueSave;
        private SerializedProperty OverwriteDefaultLightMinMax;
        private SerializedProperty DefaultLightValue;
        private SerializedProperty DefaultMinLightValue;
        private SerializedProperty DefaultMaxLightValue;
        private SerializedProperty MaxLightValue;
        private SerializedProperty MinLightValue;
        private SerializedProperty TargetShaders;
        
        // Advanced Controls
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

        // New Features
        private SerializedProperty AllowRimLightControl;
        private SerializedProperty AllowMatCapControl;
        private SerializedProperty AllowOutlineControl;
        private SerializedProperty AllowLocalLightControl;
        
        // Initial Values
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
            var parameters = serializedObject.FindProperty(nameof(LightLimitChangerSettings.Parameters));
            IsDefaultUse = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.IsDefaultUse));
            IsValueSave = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.IsValueSave));
            OverwriteDefaultLightMinMax = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.OverwriteDefaultLightMinMax));
            DefaultLightValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.DefaultLightValue));
            DefaultMinLightValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.DefaultMinLightValue));
            DefaultMaxLightValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.DefaultMaxLightValue));
            MaxLightValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.MaxLightValue));
            MinLightValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.MinLightValue));
            TargetShaders = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.TargetShaders));
            
            AllowColorTempControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowColorTempControl));
            AllowSaturationControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowSaturationControl));
            AllowHueControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowHueControl));
            AllowValueControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowValueControl));
            AllowGammaControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowGammaControl));
            AllowMonochromeControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowMonochromeControl));
            AllowUnlitControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowUnlitControl));
            AllowEmissionControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowEmissionControl));
            AllowShadowEnvControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowShadowEnvControl));
            AllowVertexLightControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowVertexLightControl));
            AllowDistanceFadeControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowDistanceFadeControl));
            AllowLightDirectionControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowLightDirectionControl));
            
            AllowRimLightControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowRimLightControl));
            AllowMatCapControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowMatCapControl));
            AllowOutlineControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowOutlineControl));
            AllowLocalLightControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AllowLocalLightControl));

            InitialTempControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialTempControlValue));
            InitialSaturationControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialSaturationControlValue));
            InitialHueControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialHueControlValue));
            InitialValueControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialValueControlValue));
            InitialGammaControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialGammaControlValue));
            InitialMonochromeControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialMonochromeControlValue));
            InitialUnlitControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialUnlitControlValue));
            InitialShadowEnvControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialShadowEnvControlValue));
            InitialVertexLightControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialVertexLightControlValue));
            InitialDistanceFadeControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialDistanceFadeControlValue));
            InitialLightDirectionControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialLightDirectionControlValue));
            
            InitialRimLightControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialRimLightControlValue));
            InitialMatCapControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialMatCapControlValue));
            InitialOutlineControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialOutlineControlValue));
            InitialLocalLightControlValue = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.InitialLocalLightControlValue));

            AddResetButton = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.AddResetButton));
            IsSeparateLightControl = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.IsSeparateLightControl));
            IsGroupingAdditionalControls = parameters.FindPropertyRelative(nameof(LightLimitChangerParameters.IsGroupingAdditionalControls));
            Excludes = serializedObject.FindProperty(nameof(LightLimitChangerSettings.Excludes));
            WriteDefaults = serializedObject.FindProperty(nameof(LightLimitChangerSettings.WriteDefaults));
        }

        public override void OnInspectorGUI()
        {
            GUIStyle boldLabel = new GUIStyle(EditorStyles.label) { fontStyle = FontStyle.Bold, fontSize = 15};
            
            if (!IsWindowMode)
            {
                Utils.ShowVersionInfo();
                Utils.ShowDocumentLink();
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

                using (new EditorGUILayout.VerticalScope(GUI.skin.box))
                {
                    EditorGUILayout.LabelField(Localization.S("category.save_settings"), boldLabel);
                    EditorGUILayout.Space(5);
                    
                    var settings = target as LightLimitChangerSettings;
                    var parameter = settings?.Parameters;
                    EditorGUI.BeginDisabledGroup(parameter == null || PrefabUtility.IsPartOfAnyPrefab(target) == false);

                    ApplySettingToAvatar = GUILayout.Button(Localization.S("label.apply_settings_avatar"), EditorStyles.miniButton);
                    if (ApplySettingToAvatar)
                    {
                        LightLimitChangerPrefab.SavePrefabSetting(serializedObject);
                    }
                    ApplySettingToProject = GUILayout.Button(Localization.S("label.apply_settings_project"), EditorStyles.miniButton);
                    if (ApplySettingToProject)
                    {
                        if (EditorUtility.DisplayDialog(Localization.S("Window.info.gloabl_settings.save"), Localization.S("Window.info.global_settings.save_message"), Localization.S("Window.info.choice.apply_save"), Localization.S("Window.info.cancel")))
                        {
                            LightLimitChangerPrefab.SavePrefabSettingAsGlobal(serializedObject, parameter);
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

            if (!IsWindowMode)
            {
                EditorGUILayout.Separator();
                Localization.ShowLocalizationUI();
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
            
            // Set reasonable defaults if needed (though defaults are already set in class)
            // But forcing them ON is the key.
            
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
        }
    }
}