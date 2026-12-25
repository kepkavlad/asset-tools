using System.IO;
using UnityEditor;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Window that replaces an asset with a file from disk.
    /// </summary>
    public sealed class ReplaceAssetWindow : EditorWindow
    {
        private const string MENU_NAME = "Asset Tools/Replace Asset";
        private const string CONTEXT_MENU_PATH = "Assets/Replace From Disk";
        private const string WINDOW_TITLE = "Replace Asset";
        private const string ASSETS_ROOT = "Assets/";
        private const string BROWSE_TITLE = "New file";
        private const char EXTENSION_SEPARATOR = '.';
        private const float MIN_WIDTH = 480f;
        private const float MIN_HEIGHT = 320f;
        private const float BROWSE_WIDTH = 80f;
        private const int MAX_LISTED_DEPENDENTS = 50;

        [SerializeField]
        private Object _asset;

        [SerializeField]
        private string _sourcePath = string.Empty;

        private ReplaceReport _report;
        private string _message = string.Empty;
        private bool _isMessageError;
        private string _backupAssetPath;
        private bool _isDependentsExpanded;
        private Vector2 _scroll;

        private string AssetPath => _asset == null ? string.Empty : AssetDatabase.GetAssetPath(_asset);

        private void OnEnable()
        {
            RefreshBackup();
        }

        private void OnGUI()
        {
            DrawSelection();
            DrawReplaceButton();
            DrawBackup();
            DrawMessage();

            using EditorGUILayout.ScrollViewScope scroll = new(_scroll);
            _scroll = scroll.scrollPosition;
            DrawReport();
        }

        [MenuItem(MENU_NAME)]
        private static void OpenFromMenu()
        {
            Open(null);
        }

        [MenuItem(CONTEXT_MENU_PATH)]
        private static void OpenFromContext()
        {
            Open(Selection.activeObject);
        }

        [MenuItem(CONTEXT_MENU_PATH, true)]
        private static bool CanOpenFromContext()
        {
            return IsReplaceable(Selection.activeObject);
        }

        private static void Open(Object asset)
        {
            ReplaceAssetWindow window = GetWindow<ReplaceAssetWindow>(WINDOW_TITLE);
            window.minSize = new Vector2(MIN_WIDTH, MIN_HEIGHT);

            if (IsReplaceable(asset) == false) return;

            window._asset = asset;
            window.ClearResult();
        }

        private static bool IsReplaceable(Object asset)
        {
            if (asset == null) return false;

            string path = AssetDatabase.GetAssetPath(asset);

            return path.StartsWith(ASSETS_ROOT, System.StringComparison.Ordinal)
                && AssetDatabase.IsValidFolder(path) == false;
        }

        private static MessageType ToMessageType(ReplaceIssueSeverity severity)
        {
            return severity switch
            {
                ReplaceIssueSeverity.Error => MessageType.Error,
                ReplaceIssueSeverity.Warning => MessageType.Warning,
                _ => MessageType.Info
            };
        }

        private void DrawSelection()
        {
            EditorGUI.BeginChangeCheck();
            _asset = EditorGUILayout.ObjectField("Old asset", _asset, typeof(Object), false);

            if (EditorGUI.EndChangeCheck()) ClearResult();

            using (new EditorGUILayout.HorizontalScope())
            {
                _sourcePath = EditorGUILayout.TextField("New file", _sourcePath);

                if (GUILayout.Button("Browse...", GUILayout.Width(BROWSE_WIDTH)))
                {
                    Browse();
                }
            }
        }

        private void DrawReplaceButton()
        {
            EditorGUILayout.HelpBox("The old file is overwritten by the new one; the GUID and .meta (import settings) are kept. "
                + "New animations are added to a custom clip list. "
                + "A backup is made before replacing, so the last replacement can be reverted.",
                MessageType.None);

            bool canReplace = IsReplaceable(_asset) && File.Exists(_sourcePath);

            EditorGUI.BeginDisabledGroup(canReplace == false);

            bool isClicked = GUILayout.Button("Replace");

            EditorGUI.EndDisabledGroup();

            if (isClicked == false) return;

            Replace();
            GUIUtility.ExitGUI();
        }

        private void DrawBackup()
        {
            if (_backupAssetPath == null) return;

            EditorGUILayout.HelpBox($"Last replacement: {_backupAssetPath}. "
                + "The backup is stored in Library until the next replacement.",
                MessageType.Info);

            if (GUILayout.Button("Revert last replacement") == false) return;

            Revert();
            GUIUtility.ExitGUI();
        }

        private void DrawMessage()
        {
            if (string.IsNullOrEmpty(_message)) return;

            EditorGUILayout.HelpBox(_message, _isMessageError ? MessageType.Error : MessageType.Info);
        }

        private void DrawReport()
        {
            if (_report == null) return;

            EditorGUILayout.LabelField($"Report: {_report.AssetPath}", EditorStyles.boldLabel);

            if (_report.IsModel == false)
            {
                EditorGUILayout.HelpBox("No structure checks for this file type.", MessageType.Info);
            }
            else if (_report.Issues.Count == 0)
            {
                EditorGUILayout.HelpBox("No differences from the old structure found.", MessageType.Info);
            }

            foreach (ReplaceIssue issue in _report.Issues)
            {
                EditorGUILayout.HelpBox(issue.Message, ToMessageType(issue.Severity));
            }

            DrawDependents();
        }

        private void DrawDependents()
        {
            _isDependentsExpanded = EditorGUILayout.Foldout(_isDependentsExpanded, $"Referenced by ({_report.Dependents.Count})", true);

            if (_isDependentsExpanded == false) return;

            int shown = Mathf.Min(_report.Dependents.Count, MAX_LISTED_DEPENDENTS);

            for (int index = 0; index < shown; index++)
            {
                string path = _report.Dependents[index];

                if (GUILayout.Button(path, EditorStyles.miniButtonLeft) == false) continue;

                Object target = AssetDatabase.LoadMainAssetAtPath(path);

                if (target != null)
                {
                    EditorGUIUtility.PingObject(target);
                }
            }

            int hidden = _report.Dependents.Count - shown;

            if (hidden > 0)
            {
                EditorGUILayout.LabelField($"and {hidden} more");
            }
        }

        private void Browse()
        {
            string extension = Path.GetExtension(AssetPath).TrimStart(EXTENSION_SEPARATOR);
            string directory = string.IsNullOrEmpty(_sourcePath) ? string.Empty : Path.GetDirectoryName(_sourcePath);
            string selected = EditorUtility.OpenFilePanel(BROWSE_TITLE, directory, extension);

            if (string.IsNullOrEmpty(selected) == false)
            {
                _sourcePath = selected;
            }

            GUIUtility.ExitGUI();
        }

        private void Replace()
        {
            if (AssetReplacer.TryReplace(AssetPath, _sourcePath, out ReplaceReport report, out string error))
            {
                _report = report;
                SetMessage(string.Empty, false);
            }
            else
            {
                _report = null;
                SetMessage(error, true);
            }

            RefreshBackup();
        }

        private void Revert()
        {
            bool isReverted = AssetReplacer.TryRevert(out string message);

            _report = null;
            SetMessage(message, isReverted == false);
            RefreshBackup();
        }

        private void ClearResult()
        {
            _report = null;
            SetMessage(string.Empty, false);
        }

        private void SetMessage(string message, bool isError)
        {
            _message = message;
            _isMessageError = isError;
        }

        private void RefreshBackup()
        {
            _backupAssetPath = AssetReplacer.HasBackup(out string assetPath) ? assetPath : null;
        }
    }
}
