using System.Collections.Generic;
using System.Linq;
using nadena.dev.modular_avatar.core;
using UnityEditor;
using UnityEngine;
using VRC.SDK3.Avatars.Components;

namespace pm.booth.appwizz.vrlight
{
    public static class VRLight
    {
        public const string Title = "VRLight";
        private const string ContextMenuPath = "GameObject/VRLight/Setup";
        private const int ContextMenuPriority = 49;

        [MenuItem(ContextMenuPath, true, ContextMenuPriority)]
        public static bool ValidateApplytoAvatar(MenuCommand command) => Selection.gameObjects.Any(x => x.TryGetComponent<VRCAvatarDescriptor>(out _));

        [MenuItem(ContextMenuPath, false, ContextMenuPriority)]
        public static void ApplytoAvatar(MenuCommand command)
        {
            var target = command.context as GameObject;
            if (target == null || !target.TryGetComponent<VRCAvatarDescriptor>(out _))
            {
                return;
            }

            if (target.TryGetComponentInChildren<VRLightSettings>(out var settings))
            {
                EditorUtility.DisplayDialog("VRLight Setup", string.Format(Localization.S("Window.info.error.already_setup"), target.name), "OK");
                Selection.activeGameObject = settings.gameObject;
                return;
            }

            var prefab = GeneratePrefab(target.transform);
            EditorGUIUtility.PingObject(prefab);
            Selection.objects = Selection.gameObjects.Where(x => x.TryGetComponent<VRLightSettings>(out _)).Append(prefab).ToArray();
        }

        [MenuItem("CONTEXT/VRLightSettings/Manual Bake (For Advanced User)")]
        public static void ManualBake(MenuCommand command)
        {
            if (!(EditorUtility.SaveFilePanelInProject("Save", $"VRLight_{GUID.Generate()}", "asset", "") is string path))
                return;

            var session = new Passes.Session();
            var container = new nadena.dev.ndmf.runtime.GeneratedAssets();
            AssetDatabase.CreateAsset(container, path);

            var cache = new VRLightObjectCache() { Container = container };
            var settings = command.context as VRLightSettings;
            var avatarRoot = settings.GetComponentInParent<VRCAvatarDescriptor>().gameObject;
            session.InitializeSession(settings, cache);
            Passes.GenerateAnimationsPass.Run(avatarRoot, session, cache);
            Passes.FinalizePass.Run(avatarRoot, session, cache);
            AssetDatabase.SaveAssets();
        }

        private static GameObject GeneratePrefab(Transform parent = null)
        {
            var prefabObj = VRLightPrefab.Object;
            var prefab = prefabObj != null ? PrefabUtility.InstantiatePrefab(prefabObj, parent) as GameObject : CreateNonPrefabVRLight();
            Undo.RegisterCreatedObjectUndo(prefab, "Apply VRLight");

            if (prefab.GetComponent<VRLightSettings>() == null)
                prefab.AddComponent<VRLightSettings>();

            return prefab;

            GameObject CreateNonPrefabVRLight()
            {
                var obj = new GameObject("VRLight", typeof(VRLightSettings), typeof(ModularAvatarMenuInstaller));
                obj.transform.parent = parent;
                return obj;
            }
        }
    }
}