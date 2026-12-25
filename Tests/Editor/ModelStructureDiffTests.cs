using kepkavlad.AssetTools.Editor.Replacement;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEditor;

namespace kepkavlad.AssetTools.Tests
{
    /// <summary>
    /// Tests of the model structure comparison.
    /// </summary>
    public class ModelStructureDiffTests
    {
        private const int BASE_VERTEX_COUNT = 100;
        private const float BASE_SIZE = 2f;
        private const float SIZE_WITHIN_TOLERANCE = 2.05f;
        private const float SIZE_OUTSIDE_TOLERANCE = 3f;
        private const int MANY_NODES_COUNT = 12;
        private const string HIDDEN_NAMES_TEXT = "and 4 more";

        [Test]
        public void Compare_SameStructure_ReturnsNoIssues()
        {
            Assert.That(ModelStructureDiff.Compare(CreateStructure(), CreateStructure()), Is.Empty);
        }

        [Test]
        public void Compare_MissingNode_ReturnsError()
        {
            ModelStructure after = CreateStructure();
            after.Nodes.Remove("Hips/Spine");

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Error);
        }

        [Test]
        public void Compare_ManyMissingNodes_ListsLimitedNamesWithRemainder()
        {
            ModelStructure before = CreateStructure();

            for (int index = 0; index < MANY_NODES_COUNT; index++)
            {
                before.Nodes.Add($"Extra{index:00}");
            }

            ReplaceIssue issue = ModelStructureDiff.Compare(before, CreateStructure())[0];

            Assert.That(issue.Message, Does.Contain(HIDDEN_NAMES_TEXT));
            Assert.That(issue.Message, Does.Contain("Extra00"));
            Assert.That(issue.Message, Does.Not.Contain("Extra11"));
        }

        [Test]
        public void Compare_ChangedAnimationType_ReturnsError()
        {
            ModelStructure after = CreateStructure();
            after.AnimationType = ModelImporterAnimationType.Human;

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Error);
        }

        [Test]
        public void Compare_OwnAvatarInvalid_ReturnsError()
        {
            ModelStructure after = CreateStructure();
            after.RequiresOwnAvatar = true;
            after.HasValidAvatar = false;

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Error);
        }

        [Test]
        public void Compare_OwnAvatarValid_ReturnsNoIssues()
        {
            ModelStructure after = CreateStructure();
            after.RequiresOwnAvatar = true;
            after.HasValidAvatar = true;

            Assert.That(ModelStructureDiff.Compare(CreateStructure(), after), Is.Empty);
        }

        [Test]
        public void Compare_MissingClip_ReturnsWarning()
        {
            ModelStructure after = CreateStructure();
            after.Clips.Clear();

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Warning);
        }

        [Test]
        public void Compare_AddedClip_ReturnsInfo()
        {
            ModelStructure after = CreateStructure();
            after.Clips.Add("Run");

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Info);
        }

        [Test]
        public void Compare_ChangedMeshCount_ReturnsWarning()
        {
            ModelStructure after = CreateStructure();
            after.MeshCount++;

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Warning);
        }

        [Test]
        public void Compare_ChangedVertexCount_ReturnsInfo()
        {
            ModelStructure after = CreateStructure();
            after.VertexCount++;

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Info);
        }

        [Test]
        public void Compare_SizeWithinTolerance_ReturnsNoIssues()
        {
            ModelStructure after = CreateStructure();
            after.LargestMeshSize = SIZE_WITHIN_TOLERANCE;

            Assert.That(ModelStructureDiff.Compare(CreateStructure(), after), Is.Empty);
        }

        [Test]
        public void Compare_SizeOutsideTolerance_ReturnsWarning()
        {
            ModelStructure after = CreateStructure();
            after.LargestMeshSize = SIZE_OUTSIDE_TOLERANCE;

            AssertSingleIssue(ModelStructureDiff.Compare(CreateStructure(), after), ReplaceIssueSeverity.Warning);
        }

        private static ModelStructure CreateStructure()
        {
            ModelStructure structure = new()
            {
                AnimationType = ModelImporterAnimationType.Generic,
                MeshCount = 1,
                MaterialSlotCount = 1,
                VertexCount = BASE_VERTEX_COUNT,
                LargestMeshSize = BASE_SIZE
            };

            structure.Nodes.Add("Hips");
            structure.Nodes.Add("Hips/Spine");
            structure.Clips.Add("Idle");

            return structure;
        }

        private static void AssertSingleIssue(List<ReplaceIssue> issues, ReplaceIssueSeverity severity)
        {
            Assert.That(issues, Has.Count.EqualTo(1));
            Assert.That(issues[0].Severity, Is.EqualTo(severity));
        }
    }
}
