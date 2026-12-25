using System.Collections.Generic;
using UnityEditor;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Snapshot of an imported model, compared before and after the replacement.
    /// </summary>
    public sealed class ModelStructure
    {
        /// <summary>
        /// Hierarchy node paths relative to the root.
        /// </summary>
        public HashSet<string> Nodes { get; } = new();

        /// <summary>
        /// Names of the clips imported from the file.
        /// </summary>
        public HashSet<string> Clips { get; } = new();

        /// <summary>
        /// Animation type of the importer.
        /// </summary>
        public ModelImporterAnimationType AnimationType { get; set; }

        /// <summary>
        /// Whether the file is expected to create its own Humanoid Avatar.
        /// </summary>
        public bool RequiresOwnAvatar { get; set; }

        /// <summary>
        /// Whether the file has a valid Humanoid Avatar.
        /// </summary>
        public bool HasValidAvatar { get; set; }

        /// <summary>
        /// Number of meshes.
        /// </summary>
        public int MeshCount { get; set; }

        /// <summary>
        /// Total number of material slots on renderers.
        /// </summary>
        public int MaterialSlotCount { get; set; }

        /// <summary>
        /// Total number of vertices.
        /// </summary>
        public int VertexCount { get; set; }

        /// <summary>
        /// Diagonal of the largest mesh bounds, used to detect a scale change.
        /// </summary>
        public float LargestMeshSize { get; set; }
    }
}