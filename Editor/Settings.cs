using UnityEditor;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor
{
    /// <summary>
    /// Project-wide settings of the package. Stored in <c>ProjectSettings/AssetToolsSettings.asset</c>.
    /// </summary>
    [FilePath("ProjectSettings/AssetToolsSettings.asset", FilePathAttribute.Location.ProjectFolder)]
    internal sealed class Settings : ScriptableSingleton<Settings>
    {
        private const string ASSETS_ROOT = "Assets";

        [SerializeField]
        [Tooltip("Folder the Reserialize Assets command rewrites.")]
        private string _searchRoot = ASSETS_ROOT;
        internal const string SEARCH_ROOT_PROPERTY_NAME = nameof(_searchRoot);

        /// <summary>
        /// Folder to reserialize, without a trailing slash.
        /// </summary>
        internal string SearchRoot => _searchRoot.TrimEnd('/');

        /// <summary>
        /// Checks that the search root exists and logs an error if it does not.
        /// </summary>
        /// <returns><see langword="true"/> if the settings are valid.</returns>
        internal bool TryValidate()
        {
            if (AssetDatabase.IsValidFolder(SearchRoot)) return true;

            Debug.LogError($"[Asset Tools] Search Root '{_searchRoot}' is not a project folder. Fix it in Project Settings > Asset Tools.");
            return false;
        }

        /// <summary>
        /// Writes the settings to disk.
        /// </summary>
        internal void Persist()
        {
            Save(true);
        }
    }
}