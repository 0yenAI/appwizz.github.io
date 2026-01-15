using UnityEngine;
using UnityEditor;

namespace pm.booth.appwizz.vrlight
{
    /// <summary>
    /// Custom Shader GUI for advanced toon shaders.
    /// Provides validation and warning functionality for shader settings.
    /// Implements Section 7.1 of the NPR Technical Report.
    /// </summary>
    public class AdvancedToonShaderGUI : ShaderGUI
    {
        /// <summary>
        /// Main GUI rendering method for the material inspector.
        /// </summary>
        /// <param name="materialEditor">The material editor instance.</param>
        /// <param name="properties">Array of material properties.</param>
        public override void OnGUI(MaterialEditor materialEditor, MaterialProperty[] properties)
        {
            // 1. Draw default property fields
            base.OnGUI(materialEditor, properties);

            // 2. Get reference to the target material
            Material targetMat = materialEditor.target as Material;
            if (targetMat == null)
            {
                return;
            }

            // 3. Execute consistency check functions
            CheckBacklightConsistency(targetMat);
            CheckUnlitConfiguration(targetMat);
            CheckMinBrightnessConfiguration(targetMat);
        }

        /// <summary>
        /// Checks for backlight setting inconsistencies between UI and shader keywords.
        /// </summary>
        /// <param name="mat">The material to check.</param>
        private void CheckBacklightConsistency(Material mat)
        {
            // Check if backlight is enabled in UI (e.g., _UseBacklight property > 0.5)
            bool isBacklightEnabledInUI = mat.HasProperty("_UseBacklight") && mat.GetFloat("_UseBacklight") > 0.5f;
            
            // Check internal keyword state
            bool isKeywordActive = mat.IsKeywordEnabled("_BACKLIGHT_ON");

            // Display warning if there's an inconsistency
            if (isBacklightEnabledInUI && !isKeywordActive)
            {
                EditorGUILayout.HelpBox(
                    "Warning: Backlight is enabled in UI but shader keyword '_BACKLIGHT_ON' is disabled.\n" +
                    "This feature will not work in-game. Click 'Fix' to correct this.", 
                    MessageType.Warning
                );

                if (GUILayout.Button("Fix Keywords"))
                {
                    mat.EnableKeyword("_BACKLIGHT_ON");
                    EditorUtility.SetDirty(mat);
                }
            }
        }
        
        /// <summary>
        /// Checks for missing main texture configuration.
        /// </summary>
        /// <param name="mat">The material to check.</param>
        private void CheckUnlitConfiguration(Material mat)
        {
            if (mat.HasProperty("_MainTex") && mat.GetTexture("_MainTex") == null)
            {
                EditorGUILayout.HelpBox(
                    "Notice: Main texture is not set. The material will render as white.", 
                    MessageType.Info
                );
            }
        }

        /// <summary>
        /// Checks if Min Brightness is set appropriately for dark world visibility.
        /// Per NPR Technical Report Section 2.1.1, recommended value is 0.1-0.25.
        /// </summary>
        /// <param name="mat">The material to check.</param>
        private void CheckMinBrightnessConfiguration(Material mat)
        {
            // Check for lilToon property
            if (mat.HasProperty("_LightMinLimit"))
            {
                float minLight = mat.GetFloat("_LightMinLimit");
                if (minLight < 0.05f)
                {
                    EditorGUILayout.HelpBox(
                        "Tip: Min Brightness is very low (" + minLight.ToString("F2") + "). " +
                        "For better visibility in dark worlds, consider setting it to 0.1-0.25.",
                        MessageType.Info
                    );
                }
            }
            // Check for Poiyomi property
            else if (mat.HasProperty("_LightingMinLightBrightness"))
            {
                float minLight = mat.GetFloat("_LightingMinLightBrightness");
                if (minLight < 0.05f)
                {
                    EditorGUILayout.HelpBox(
                        "Tip: Min Light Brightness is very low (" + minLight.ToString("F2") + "). " +
                        "For better visibility in dark worlds, consider setting it to 0.1-0.25.",
                        MessageType.Info
                    );
                }
            }
        }
    }
}
