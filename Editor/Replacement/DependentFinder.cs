using System;
using System.Collections.Generic;
using UnityEditor;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Finds assets that reference a file directly.
    /// </summary>
    internal static class DependentFinder
    {
        private const string ASSETS_ROOT = "Assets/";
        private const string PROGRESS_TITLE = "Replace Asset";
        private const string PROGRESS_INFO = "Searching for assets that reference the file";
        private const int PROGRESS_STEP = 64;

        private static readonly string[] _extensions =
        {
            ".prefab", ".unity", ".asset", ".controller", ".overrideController", ".mat", ".anim", ".mask", ".fbx"
        };

        /// <summary>
        /// Finds assets that have the file among their dependencies.
        /// </summary>
        /// <param name="assetPath">Asset path.</param>
        /// <returns>Sorted paths of the referencing assets.</returns>
        public static List<string> Find(string assetPath)
        {
            List<string> dependents = new();
            string[] candidates = AssetDatabase.GetAllAssetPaths();

            try
            {
                for (int index = 0; index < candidates.Length; index++)
                {
                    string candidate = candidates[index];

                    if (index % PROGRESS_STEP == 0)
                    {
                        EditorUtility.DisplayProgressBar(PROGRESS_TITLE, PROGRESS_INFO, (float)index / candidates.Length);
                    }

                    if (IsCandidate(candidate, assetPath) == false) continue;

                    if (Array.IndexOf(AssetDatabase.GetDependencies(candidate, false), assetPath) < 0) continue;

                    dependents.Add(candidate);
                }
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            dependents.Sort(StringComparer.Ordinal);

            return dependents;
        }

        private static bool IsCandidate(string candidate, string assetPath)
        {
            if (candidate == assetPath) return false;

            if (candidate.StartsWith(ASSETS_ROOT, StringComparison.Ordinal) == false) return false;

            foreach (string extension in _extensions)
            {
                if (candidate.EndsWith(extension, StringComparison.OrdinalIgnoreCase)) return true;
            }

            return false;
        }
    }
}
