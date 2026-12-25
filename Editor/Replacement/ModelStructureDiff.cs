using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Compares the structure before and after a replacement and lists the differences.
    /// </summary>
    public static class ModelStructureDiff
    {
        private const int MAX_LISTED_NAMES = 8;
        private const float UNCHANGED_RATIO = 1f;
        private const float SIZE_TOLERANCE = 0.05f;
        private const string RATIO_FORMAT = "0.##";
        private const string NAME_SEPARATOR = ", ";

        /// <summary>
        /// Compares two snapshots.
        /// </summary>
        /// <param name="before">Structure before the replacement.</param>
        /// <param name="after">Structure after the replacement.</param>
        /// <returns>Differences; an empty list if the structures match.</returns>
        public static List<ReplaceIssue> Compare(ModelStructure before, ModelStructure after)
        {
            List<ReplaceIssue> issues = new();

            AddNodeIssues(issues, before, after);
            AddRigIssues(issues, before, after);
            AddClipIssues(issues, before, after);
            AddMeshIssues(issues, before, after);

            return issues;
        }

        /// <summary>
        /// Joins names for a report message and truncates a long list.
        /// </summary>
        /// <param name="names">Names.</param>
        /// <returns>Comma-separated names.</returns>
        internal static string FormatNames(List<string> names)
        {
            int shown = Mathf.Min(names.Count, MAX_LISTED_NAMES);
            string text = string.Join(NAME_SEPARATOR, names.GetRange(0, shown));
            int hidden = names.Count - shown;

            return hidden > 0 ? $"{text} and {hidden} more" : text;
        }

        private static void AddNodeIssues(List<ReplaceIssue> issues, ModelStructure before, ModelStructure after)
        {
            List<string> missing = Difference(before.Nodes, after.Nodes);
            List<string> added = Difference(after.Nodes, before.Nodes);

            if (missing.Count > 0)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Error, $"Hierarchy nodes are missing ({missing.Count}): {FormatNames(missing)}. "
                    + "The rig is bound to bones by name and hierarchy: if a bone was renamed or moved, the binding is lost."));
            }

            if (added.Count > 0)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Info, $"New hierarchy nodes ({added.Count}): {FormatNames(added)}."));
            }
        }

        private static void AddRigIssues(List<ReplaceIssue> issues, ModelStructure before, ModelStructure after)
        {
            if (before.AnimationType != after.AnimationType)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Error, $"Animation type changed: {before.AnimationType} -> {after.AnimationType}. "
                    + "The import settings (.meta) may not suit the new file."));
            }

            if (after.RequiresOwnAvatar && after.HasValidAvatar == false)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Error, "The Humanoid Avatar is invalid after import. "
                    + "Animations that copy the Avatar from this model will not work."));
            }
        }

        private static void AddClipIssues(List<ReplaceIssue> issues, ModelStructure before, ModelStructure after)
        {
            List<string> missing = Difference(before.Clips, after.Clips);
            List<string> added = Difference(after.Clips, before.Clips);

            if (missing.Count > 0)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Warning, $"Clips are missing ({missing.Count}): {FormatNames(missing)}. "
                    + "Animator controllers and AOCs that referenced them lost those clips."));
            }

            if (added.Count > 0)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Info, $"New clips ({added.Count}): {FormatNames(added)}."));
            }
        }

        private static void AddMeshIssues(List<ReplaceIssue> issues, ModelStructure before, ModelStructure after)
        {
            if (before.MeshCount != after.MeshCount)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Warning, $"Mesh count changed: {before.MeshCount} -> {after.MeshCount}."));
            }

            if (before.MaterialSlotCount != after.MaterialSlotCount)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Warning,
                    $"Material slot count changed: {before.MaterialSlotCount} -> {after.MaterialSlotCount}. "
                    + "Prefabs with overridden materials may render incorrectly."));
            }

            if (before.VertexCount != after.VertexCount)
            {
                issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Info, $"Vertex count: {before.VertexCount} -> {after.VertexCount}."));
            }

            AddSizeIssues(issues, before, after);
        }

        private static void AddSizeIssues(List<ReplaceIssue> issues, ModelStructure before, ModelStructure after)
        {
            if (before.LargestMeshSize <= 0f) return;

            float ratio = after.LargestMeshSize / before.LargestMeshSize;

            if (Mathf.Abs(ratio - UNCHANGED_RATIO) <= SIZE_TOLERANCE) return;

            issues.Add(new ReplaceIssue(ReplaceIssueSeverity.Warning,
                $"Model size changed by a factor of {ratio.ToString(RATIO_FORMAT, CultureInfo.InvariantCulture)}. "
                + "Check attach points, colliders and prefab scale."));
        }

        private static List<string> Difference(HashSet<string> source, HashSet<string> other)
        {
            return source.Where(name => other.Contains(name) == false)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToList();
        }
    }
}
