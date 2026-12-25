using System.Collections.Generic;
using System.Linq;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Result of a replacement.
    /// </summary>
    public sealed class ReplaceReport
    {
        /// <summary>
        /// Creates a report.
        /// </summary>
        /// <param name="assetPath">Path of the replaced asset.</param>
        /// <param name="isModel">Whether the asset is a model.</param>
        /// <param name="issues">Differences in any order.</param>
        /// <param name="dependents">Assets that reference the file.</param>
        public ReplaceReport(string assetPath, bool isModel, List<ReplaceIssue> issues, List<string> dependents)
        {
            AssetPath = assetPath;
            IsModel = isModel;
            Issues = issues.OrderByDescending(issue => issue.Severity).ToList();
            Dependents = dependents;
        }

        /// <summary>
        /// Path of the replaced asset.
        /// </summary>
        public string AssetPath { get; }

        /// <summary>
        /// Whether the asset is a model.
        /// </summary>
        public bool IsModel { get; }

        /// <summary>
        /// Differences, the most serious first.
        /// </summary>
        public IReadOnlyList<ReplaceIssue> Issues { get; }

        /// <summary>
        /// Paths of the assets that reference the replaced file.
        /// </summary>
        public IReadOnlyList<string> Dependents { get; }
    }
}