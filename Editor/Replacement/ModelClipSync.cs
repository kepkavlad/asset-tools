using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Keeps the custom clip list in a model's .meta in line with the animations of the file.
    /// </summary>
    internal static class ModelClipSync
    {
        /// <summary>
        /// Reads the animations of a model file: one clip per take with the full range and default settings.
        /// </summary>
        /// <param name="assetPath">Model path.</param>
        /// <returns>Takes of the file.</returns>
        public static ModelImporterClipAnimation[] ReadTakes(string assetPath)
        {
            return GetImporter(assetPath).defaultClipAnimations;
        }

        /// <summary>
        /// Adds takes missing from the list and updates the range of untrimmed clips, then reimports the model if anything changed.
        /// An empty list is left alone: Unity then imports every take by itself.
        /// </summary>
        /// <param name="assetPath">Path of the model, already reimported with the new file.</param>
        /// <param name="oldTakes">Takes of the file before the replacement.</param>
        /// <returns>Messages about clips whose range changed.</returns>
        public static List<ReplaceIssue> Sync(string assetPath, ModelImporterClipAnimation[] oldTakes)
        {
            List<ReplaceIssue> issues = new();
            ModelImporter importer = GetImporter(assetPath);
            List<ModelImporterClipAnimation> clips = new(importer.clipAnimations);

            if (clips.Count == 0) return issues;

            List<ModelImporterClipAnimation> added = new();
            List<string> resized = new();

            foreach (ModelImporterClipAnimation take in importer.defaultClipAnimations)
            {
                List<ModelImporterClipAnimation> takeClips = clips.FindAll(clip => clip.takeName == take.takeName);

                if (takeClips.Count == 0)
                {
                    added.Add(take);
                    continue;
                }

                ModelImporterClipAnimation oldTake = Array.Find(oldTakes, candidate => candidate.takeName == take.takeName);
                Resize(takeClips, oldTake, take, resized);
            }

            if (added.Count == 0 && resized.Count == 0) return issues;

            clips.AddRange(added);
            importer.clipAnimations = clips.ToArray();
            importer.SaveAndReimport();

            if (resized.Count > 0)
            {
                string names = ModelStructureDiff.FormatNames(resized);
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Info,
                    $"Clip ranges updated to the new animation length ({resized.Count}): {names}."));
            }

            return issues;
        }

        private static ModelImporter GetImporter(string assetPath)
        {
            return (ModelImporter)AssetImporter.GetAtPath(assetPath);
        }

        private static void Resize(
            List<ModelImporterClipAnimation> clips,
            ModelImporterClipAnimation oldTake,
            ModelImporterClipAnimation newTake,
            List<string> resized)
        {
            if (oldTake == null || HasSameRange(oldTake, newTake)) return;

            foreach (ModelImporterClipAnimation clip in clips)
            {
                if (HasSameRange(clip, oldTake) == false) continue;

                clip.firstFrame = newTake.firstFrame;
                clip.lastFrame = newTake.lastFrame;
                resized.Add(clip.name);
            }
        }

        private static bool HasSameRange(ModelImporterClipAnimation first, ModelImporterClipAnimation second)
        {
            return Mathf.Approximately(first.firstFrame, second.firstFrame)
                && Mathf.Approximately(first.lastFrame, second.lastFrame);
        }
    }
}
