using UnityEditor;
using UnityEngine;

namespace pm.booth.appwizz.vrlight
{
    internal class VRLightActivationWindow : EditorWindow
    {
        private static readonly string ActivationKeyPref = "VRLight.ActivationKey";
        private static readonly string CorrectKey = "kaiv1";
        
        private string inputKey = "";
        private string errorMessage = "";

        [InitializeOnLoadMethod]
        private static void ShowWindowOnLoad()
        {
            // Check if already activated
            if (!IsActivated())
            {
                // Delay showing window to ensure Editor is fully loaded
                EditorApplication.delayCall += () =>
                {
                    Open();
                };
            }
        }

        public static void Open()
        {
             var window = GetWindow<VRLightActivationWindow>(true, "VRLight Activation", true);
             window.minSize = new Vector2(400, 200);
             window.maxSize = new Vector2(400, 200);
             window.Show();
        }

        public static bool IsActivated()
        {
            return EditorPrefs.GetString(ActivationKeyPref, "") == CorrectKey;
        }

        private void OnGUI()
        {
            var style = new GUIStyle(EditorStyles.boldLabel) { alignment = TextAnchor.MiddleCenter, fontSize = 20 };
            var errStyle = new GUIStyle(EditorStyles.label) { alignment = TextAnchor.MiddleCenter, normal = { textColor = Color.red } };

            GUILayout.FlexibleSpace();
            
            EditorGUILayout.LabelField("VRLight Activation", style);
            
            GUILayout.Space(20);

            EditorGUILayout.LabelField("Please enter your activation key:", EditorStyles.wordWrappedLabel);
            inputKey = EditorGUILayout.TextField("", inputKey);

            if (!string.IsNullOrEmpty(errorMessage))
            {
                GUILayout.Space(10);
                EditorGUILayout.LabelField(errorMessage, errStyle);
            }

            GUILayout.Space(20);

            if (GUILayout.Button("Activate", GUILayout.Height(30)))
            {
                if (inputKey == CorrectKey)
                {
                    EditorPrefs.SetString(ActivationKeyPref, inputKey);
                    EditorUtility.DisplayDialog("Success", "VRLight activated successfully!", "OK");
                    Close();
                }
                else
                {
                    errorMessage = "Invalid Activation Key.";
                }
            }

            GUILayout.FlexibleSpace();
        }
    }
}
