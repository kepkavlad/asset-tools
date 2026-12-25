using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor
{
    /// <summary>
    /// Menu command that rewrites project assets so that class names and field values are updated after refactoring.
    /// </summary>
    internal static class AssetReserializer
    {
        private const string MENU_PATH = "Asset Tools/Reserialize Assets";

        private static readonly string[] _extensions = { ".prefab", ".unity", ".asset", ".controller", ".overrideController" };

        [MenuItem(MENU_PATH)]
        private static void Reserialize()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[Reserialize] Exit Play Mode first.");
                return;
            }

            if (Settings.instance.TryValidate() == false) return;

            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo() == false) return;

            List<string> paths = CollectPaths(Settings.instance.SearchRoot + "/");
            AssetDatabase.ForceReserializeAssets(paths, ForceReserializeAssetsOptions.ReserializeAssets);
            Debug.Log($"[Reserialize] {paths.Count} assets reserialized.");
        }

        private static List<string> CollectPaths(string root)
        {
            List<string> paths = new();

            foreach (string path in AssetDatabase.GetAllAssetPaths())
            {
                if (path.StartsWith(root, StringComparison.Ordinal) == false) continue;

                foreach (string extension in _extensions)
                {
                    if (path.EndsWith(extension, StringComparison.OrdinalIgnoreCase) == false) continue;

                    paths.Add(path);
                    break;
                }
            }

            return paths;
        }
    }
}