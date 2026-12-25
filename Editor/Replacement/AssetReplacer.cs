using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Overwrites an asset file with a file from disk, keeping its GUID and .meta. Keeps a backup of the last replacement.
    /// </summary>
    public static class AssetReplacer
    {
        private const string BACKUP_FOLDER = "Library/AssetReplaceBackup";
        private const string BACKUP_FILE_NAME = "asset.backup";
        private const string BACKUP_META_NAME = "asset.meta.backup";
        private const string BACKUP_INFO_NAME = "info.json";
        private const string META_EXTENSION = ".meta";
        private const string ASSETS_ROOT = "Assets/";
        private const ImportAssetOptions IMPORT_OPTIONS = ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport;

        private static string ProjectRoot => Path.GetDirectoryName(Application.dataPath);
        private static string BackupDirectory => Path.Combine(ProjectRoot, BACKUP_FOLDER);

        /// <summary>
        /// Checks whether there is a backup of the last replacement.
        /// </summary>
        /// <param name="assetPath">Path of the asset that can be reverted.</param>
        /// <returns><see langword="true"/> if a complete backup exists.</returns>
        public static bool HasBackup(out string assetPath)
        {
            assetPath = null;
            string infoPath = Path.Combine(BackupDirectory, BACKUP_INFO_NAME);

            if (File.Exists(infoPath) == false) return false;

            BackupInfo info = JsonUtility.FromJson<BackupInfo>(File.ReadAllText(infoPath));
            assetPath = info.AssetPath;

            return string.IsNullOrEmpty(assetPath) == false;
        }

        /// <summary>
        /// Overwrites the asset with a file from disk, reimports it with the old .meta, extends the clip list and compares the structure.
        /// </summary>
        /// <param name="assetPath">Path of the old asset in the project.</param>
        /// <param name="sourceFilePath">Full path of the new file on disk.</param>
        /// <param name="report">Replacement report.</param>
        /// <param name="error">Why the replacement was not performed.</param>
        /// <returns><see langword="true"/> if the file was replaced.</returns>
        public static bool TryReplace(string assetPath, string sourceFilePath, out ReplaceReport report, out string error)
        {
            report = null;

            if (TryValidate(assetPath, sourceFilePath, out error) == false) return false;

            string targetPath = ToFullPath(assetPath);
            bool isModel = ModelStructureReader.IsModel(assetPath);
            ModelStructure before = isModel ? ModelStructureReader.Read(assetPath) : null;
            ModelImporterClipAnimation[] oldTakes = isModel ? ModelClipSync.ReadTakes(assetPath) : null;

            List<string> dependents = DependentFinder.Find(assetPath);

            if (TrySaveBackup(assetPath, targetPath, out error) == false) return false;

            List<ReplaceIssue> issues = new();

            try
            {
                File.Copy(sourceFilePath, targetPath, true);
                AssetDatabase.ImportAsset(assetPath, IMPORT_OPTIONS);

                if (isModel)
                {
                    issues.AddRange(ModelClipSync.Sync(assetPath, oldTakes));
                }
            }
            catch (Exception exception)
            {
                RestoreFiles(assetPath);
                error = $"Replacement failed ({exception.Message}). The old file has been restored.";

                return false;
            }

            if (isModel)
            {
                issues.AddRange(ModelStructureDiff.Compare(before, ModelStructureReader.Read(assetPath)));
            }

            report = new ReplaceReport(assetPath, isModel, issues, dependents);
            error = string.Empty;

            return true;
        }

        /// <summary>
        /// Restores the file and .meta from the backup of the last replacement.
        /// </summary>
        /// <param name="message">Result to show to the user.</param>
        /// <returns><see langword="true"/> if the file was reverted.</returns>
        public static bool TryRevert(out string message)
        {
            if (HasBackup(out string assetPath) == false)
            {
                message = "There is no replacement to revert.";
                return false;
            }

            try
            {
                RestoreFiles(assetPath);
                Directory.Delete(BackupDirectory, true);
            }
            catch (Exception exception)
            {
                message = $"Revert failed: {exception.Message}";
                return false;
            }

            message = $"Previous file restored: {assetPath}.";

            return true;
        }

        private static bool TryValidate(string assetPath, string sourceFilePath, out string error)
        {
            error = string.Empty;

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                error = "Exit Play Mode first.";
                return false;
            }

            if (string.IsNullOrEmpty(assetPath) ||
                assetPath.StartsWith(ASSETS_ROOT, StringComparison.Ordinal) == false ||
                AssetDatabase.IsValidFolder(assetPath))
            {
                error = "The old asset must be a file inside Assets.";
                return false;
            }

            if (File.Exists(sourceFilePath) == false)
            {
                error = "New file not found on disk.";
                return false;
            }

            if (string.Equals(Path.GetExtension(assetPath),
                Path.GetExtension(sourceFilePath),
                StringComparison.OrdinalIgnoreCase) == false)
            {
                error = $"Extensions do not match: {Path.GetExtension(assetPath)} and {Path.GetExtension(sourceFilePath)}.";
                return false;
            }

            if (string.Equals(Path.GetFullPath(sourceFilePath), ToFullPath(assetPath), StringComparison.OrdinalIgnoreCase))
            {
                error = "The new file and the old asset are the same file.";
                return false;
            }

            return true;
        }

        private static bool TrySaveBackup(string assetPath, string targetPath, out string error)
        {
            error = string.Empty;
            string directory = BackupDirectory;

            try
            {
                if (Directory.Exists(directory))
                {
                    Directory.Delete(directory, true);
                }

                Directory.CreateDirectory(directory);
                File.Copy(targetPath, Path.Combine(directory, BACKUP_FILE_NAME), false);
                File.Copy(targetPath + META_EXTENSION, Path.Combine(directory, BACKUP_META_NAME), false);

                File.WriteAllText(Path.Combine(directory, BACKUP_INFO_NAME), JsonUtility.ToJson(new BackupInfo { AssetPath = assetPath }));
            }
            catch (Exception exception)
            {
                error = $"Backup failed ({exception.Message}). The file was not changed.";
                return false;
            }

            return true;
        }

        private static void RestoreFiles(string assetPath)
        {
            string targetPath = ToFullPath(assetPath);

            File.Copy(Path.Combine(BackupDirectory, BACKUP_FILE_NAME), targetPath, true);
            File.Copy(Path.Combine(BackupDirectory, BACKUP_META_NAME), targetPath + META_EXTENSION, true);
            AssetDatabase.ImportAsset(assetPath, IMPORT_OPTIONS);
        }

        private static string ToFullPath(string assetPath)
        {
            return Path.GetFullPath(Path.Combine(ProjectRoot, assetPath));
        }

        [Serializable]
        private sealed class BackupInfo
        {
            public string AssetPath;
        }
    }
}