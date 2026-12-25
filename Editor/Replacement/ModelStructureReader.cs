using System;
using UnityEditor;
using UnityEngine;

namespace kepkavlad.AssetTools.Editor.Replacement
{
    /// <summary>
    /// Reads the structure of an imported model from the AssetDatabase.
    /// </summary>
    internal static class ModelStructureReader
    {
        private const string PREVIEW_CLIP_PREFIX = "__preview__";

        /// <summary>
        /// Checks whether the asset is a model with a <see cref="ModelImporter"/>.
        /// </summary>
        /// <param name="assetPath">Asset path.</param>
        /// <returns><see langword="true"/> if the importer is a <see cref="ModelImporter"/>.</returns>
        public static bool IsModel(string assetPath)
        {
            return AssetImporter.GetAtPath(assetPath) is ModelImporter;
        }

        /// <summary>
        /// Takes a snapshot of a model. The asset must be a model (<see cref="IsModel"/>).
        /// </summary>
        /// <param name="assetPath">Model path.</param>
        /// <returns>Structure snapshot.</returns>
        public static ModelStructure Read(string assetPath)
        {
            ModelImporter importer = (ModelImporter)AssetImporter.GetAtPath(assetPath);

            ModelStructure structure = new()
            {
                AnimationType = importer.animationType,
                RequiresOwnAvatar = importer.animationType == ModelImporterAnimationType.Human
                                    && importer.avatarSetup == ModelImporterAvatarSetup.CreateFromThisModel
            };

            GameObject root = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

            if (root != null)
            {
                ReadNodes(root, structure);
                ReadMeshes(root, structure);
            }

            foreach (UnityEngine.Object asset in AssetDatabase.LoadAllAssetsAtPath(assetPath))
            {
                ReadSubAsset(asset, structure);
            }

            return structure;
        }

        private static void ReadNodes(GameObject root, ModelStructure structure)
        {
            foreach (Transform node in root.GetComponentsInChildren<Transform>(true))
            {
                string path = AnimationUtility.CalculateTransformPath(node, root.transform);

                if (string.IsNullOrEmpty(path)) continue;

                structure.Nodes.Add(path);
            }
        }

        private static void ReadMeshes(GameObject root, ModelStructure structure)
        {
            foreach (Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                structure.MaterialSlotCount += renderer.sharedMaterials.Length;

                Mesh mesh = GetMesh(renderer);

                if (mesh == null) continue;

                structure.MeshCount++;
                structure.VertexCount += mesh.vertexCount;
                structure.LargestMeshSize = Mathf.Max(structure.LargestMeshSize, mesh.bounds.size.magnitude);
            }
        }

        private static Mesh GetMesh(Renderer renderer)
        {
            if (renderer is SkinnedMeshRenderer skinned) return skinned.sharedMesh;

            MeshFilter filter = renderer.GetComponent<MeshFilter>();

            return filter != null ? filter.sharedMesh : null;
        }

        private static void ReadSubAsset(UnityEngine.Object asset, ModelStructure structure)
        {
            switch (asset)
            {
                case AnimationClip clip when clip.name.StartsWith(PREVIEW_CLIP_PREFIX, StringComparison.Ordinal) == false:
                    structure.Clips.Add(clip.name);
                    break;

                case Avatar avatar:
                    structure.HasValidAvatar = avatar.isValid && avatar.isHuman;
                    break;
            }
        }
    }
}
