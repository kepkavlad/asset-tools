using UnityEditor;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor
{
    /// <summary>
    /// Adds the Asset Tools page to Project Settings.
    /// </summary>
    internal static class SettingsPage
    {
        private const string SETTINGS_PATH = "Project/Asset Tools";
        private const string LABEL = "Asset Tools";

        private static SerializedObject _serialized;

        [SettingsProvider]
        private static SettingsProvider Create()
        {
            return new SettingsProvider(SETTINGS_PATH, SettingsScope.Project)
            {
                label = LABEL,
                activateHandler = (_, _) => Activate(),
                deactivateHandler = () => _serialized = null,
                guiHandler = _ => DrawGui(),
                keywords = new[] { "reserialize", "search root" }
            };
        }

        private static void Activate()
        {
            // ScriptableSingleton is created as NotEditable, which would grey out the fields.
            Settings.instance.hideFlags &= ~HideFlags.NotEditable;
            _serialized = new SerializedObject(Settings.instance);
        }

        private static void DrawGui()
        {
            _serialized.Update();

            EditorGUILayout.PropertyField(_serialized.FindProperty(Settings.SEARCH_ROOT_PROPERTY_NAME));

            if (_serialized.ApplyModifiedProperties())
            {
                Settings.instance.Persist();
            }
        }
    }
}