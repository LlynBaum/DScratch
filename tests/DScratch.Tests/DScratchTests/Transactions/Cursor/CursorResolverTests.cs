using DScratch.Interactions;
using DScratch.Nodes;
using DScratch.Tests.Helpers;
using DScratch.Tests.Helpers.TestNodes;
using DScratch.Transactions.Cursor;

namespace DScratch.Tests.DScratchTests.Transactions.Cursor;

[TestFixture]
public class CursorResolverTests
{
    private TreeBuilder builder;

    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
    }

    [Test]
    public void ResolveCursorInfo_ReturnsNull_WhenAnchorAndFocusIsNull()
    {
        // Act
        var result = CursorResolver.ResolveCursorInfo(
            null,
            null,
            null,
            builder.Document);

        // Assert
        Assert.That(result, Is.Null);
    }

    [Test]
    public void ResolveCursorInfo_ThrowsInvalidOperationException_WhenAnchorIsNullAndFocusIsSet()
    {
        // Arrange
        var parent = builder.Paragraph();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() =>
            CursorResolver.ResolveCursorInfo(
                null,
                CursorTarget.StartOf(parent.Id),
                SelectionDirection.Forward,
                builder.Document));
    }

    [Test]
    public void ResolveCursorInfo_ThrowsArgumentNullException_WhenFocusIsSetAndDirectionIsNull()
    {
        // Arrange
        var parent = builder.Paragraph();
        var parent2 = builder.Paragraph();

        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            CursorResolver.ResolveCursorInfo(
                CursorTarget.StartOf(parent.Id),
                CursorTarget.StartOf(parent2.Id),
                null,
                builder.Document));
    }

    private class ActiveTarget : CursorResolverTests
    {
        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedBlockNodeId([Values] CursorEdge edge)
        {
            // Arrange
            var parent = builder.Paragraph(p => { p.Text("test"); });

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(parent.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedOffset = edge is CursorEdge.Start ? 0 : 4;
                var expectedTargetNode = edge is CursorEdge.Start ? parent : parent.FirstChild!;
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(expectedTargetNode.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedOffset));
                Assert.That(result.FocusId, Is.EqualTo(expectedTargetNode.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedOffset));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedBlockRange(
            [Values] CursorEdge anchorEdge,
            [Values] CursorEdge focusEdge,
            [Values(SelectionDirection.Forward, SelectionDirection.Backward)]
            SelectionDirection direction)
        {
            // Arrange
            var parent = builder.Paragraph(p => { p.Text("Hello"); });
            var parent2 = builder.Paragraph(p => { p.Text("World"); });

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(parent.Id, anchorEdge),
                new CursorTarget(parent2.Id, focusEdge),
                direction,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedAnchorOffset = anchorEdge == CursorEdge.Start ? 0 : 5;
                var expectedAnchorNode = anchorEdge is CursorEdge.Start ? parent : parent.FirstChild!;
                
                var expectedFocusOffset = focusEdge == CursorEdge.Start ? 0 : 5;
                var expectedFocusNode = focusEdge is CursorEdge.Start ? parent2 : parent2.FirstChild!;
                
                Assert.That(result.Direction, Is.EqualTo(direction));
                Assert.That(result.AnchorId, Is.EqualTo(expectedAnchorNode.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedAnchorOffset));
                Assert.That(result.FocusId, Is.EqualTo(expectedFocusNode.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedFocusOffset));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedTextNode(
            [Values] CursorEdge edge,
            [Values(0, 2, 4)] int charIndex)
        {
            // Arrange
            TextNode text = null!;
            builder.Paragraph(p => { text = p.Text("Hello"); });

            var targetId = new NodeId(text.Id.Client, text.Id.Clock + charIndex);

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(targetId, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedOffset = edge is CursorEdge.Start ? charIndex : charIndex + 1;
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(text.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedOffset));
                Assert.That(result.FocusId, Is.EqualTo(text.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedOffset));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedTextRange(
            [Values] CursorEdge anchorEdge,
            [Values] CursorEdge focusEdge,
            [Values(SelectionDirection.Forward, SelectionDirection.Backward)]
            SelectionDirection direction)
        {
            // Arrange
            TextNode text1 = null!;
            TextNode text2 = null!;
            builder.Paragraph(p => { text1 = p.Text("Hello"); });
            builder.Paragraph(p => { text2 = p.Text("World"); });

            var anchorTargetId = new NodeId(text1.Id.Client, text1.Id.Clock + 1);
            var focusTargetId = new NodeId(text2.Id.Client, text2.Id.Clock + 3);

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(anchorTargetId, anchorEdge),
                new CursorTarget(focusTargetId, focusEdge),
                direction,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedAnchorOffset = anchorEdge is CursorEdge.Start ? 1 : 2;
                var expectedFocusOffset = focusEdge is CursorEdge.Start ? 3 : 4;
                Assert.That(result.Direction, Is.EqualTo(direction));
                Assert.That(result.AnchorId, Is.EqualTo(text1.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedAnchorOffset));
                Assert.That(result.FocusId, Is.EqualTo(text2.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedFocusOffset));
            }
        }
    }

    private class DeletedTarget : CursorResolverTests
    {
        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithNearestActiveBlock_WhenNodeIsDeleted([Values] CursorEdge edge)
        {
            // Arrange
            var previousParent = builder.Paragraph();
            var parent = builder.Paragraph(p => { p.Text("test"); });
            var nextParent = builder.Paragraph();

            parent.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(parent.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedParent = edge is CursorEdge.Start ? previousParent : nextParent;
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(expectedParent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(expectedParent.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithAdjacentActiveText_WhenTextNodeIsDeleted([Values] CursorEdge edge)
        {
            // Arrange
            TextNode previousText = null!;
            TextNode deletedText = null!;
            TextNode nextText = null!;

            builder.Paragraph(p =>
            {
                previousText = p.Text("hello");
                deletedText = p.Text("world");
                nextText = p.Text("!");
            });

            deletedText.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(deletedText.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedNode = edge is CursorEdge.Start ? previousText : nextText;
                var expectedOffset = edge is CursorEdge.Start ? previousText.Length : 0;
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(expectedNode.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedOffset));
                Assert.That(result.FocusId, Is.EqualTo(expectedNode.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedOffset));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_FromOutermostDeletedAncestor_WhenNestedDeletedNodesHaveActiveSiblings(
            [Values] CursorEdge edge,
            [Values(true, false)] bool deleteTarget)
        {
            // Arrange
            TestBlockElementNode deletedBlock = null!;
            TextNode targetText = null!;
            
            var previousParent = builder.Paragraph();
            var deletedParent = builder.Paragraph(p =>
            {
                p.Text("active-before-link");
                deletedBlock = p.TestBlockElementNode(configureChildNodes: l =>
                {
                    l.Text("active-before-target");
                    targetText = l.Text("target");
                    l.Text("active-after-target");
                });
                p.Text("active-after-link");
            });
            var nextParent = builder.Paragraph();

            deletedParent.Delete();
            deletedBlock.Delete();
            if (deleteTarget)
            {
                targetText.Delete();
            }

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(targetText.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                var expectedParent = edge is CursorEdge.Start ? previousParent : nextParent;
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(expectedParent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(expectedParent.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithNextActiveNode_WhenNodeIsDeletedAndHasNoActivePreviousNodes(
            [Values] CursorEdge edge)
        {
            // Arrange
            var deletedBefore = builder.Paragraph();
            var deletedParent = builder.Paragraph(p => { p.Text("test"); });
            var deletedBetween = builder.Paragraph();
            var nextParent = builder.Paragraph();

            deletedBefore.Delete();
            deletedParent.Delete();
            deletedBetween.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(deletedParent.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(nextParent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(nextParent.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithPreviousActiveTextWhenAvailable_WhenNodeIsDeleted()
        {
            // Arrange
            TextNode expectedText = null!;
            builder.Paragraph(p =>
            {
                p.Text("hello");
                expectedText = p.Text("world");
                p.Text("deleted-trailing").Delete();
            });
            var deletedParent = builder.Paragraph(p => { p.Text("test"); });
            builder.Paragraph(p => { p.Text("next"); });

            deletedParent.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                CursorTarget.StartOf(deletedParent.Id),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(expectedText.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedText.Length));
                Assert.That(result.FocusId, Is.EqualTo(expectedText.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedText.Length));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithPreviousActiveNode_WhenNodeIsDeletedAndHasNoActiveNextNodes(
            [Values] CursorEdge edge)
        {
            // Arrange
            var previousParent = builder.Paragraph();
            var deletedBetween = builder.Paragraph();
            var deletedParent = builder.Paragraph(p => { p.Text("test"); });
            var deletedAfter = builder.Paragraph();

            deletedBetween.Delete();
            deletedParent.Delete();
            deletedAfter.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(deletedParent.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(previousParent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(previousParent.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithPreviousActiveTextWhenAvailable_WhenNodeIsDeletedAndHasNoActiveNextNodes([Values] CursorEdge edge)
        {
            // Arrange
            TextNode expectedText = null!;
            builder.Paragraph(p =>
            {
                p.Text("hello");
                expectedText = p.Text("world");
                p.Text("deleted-trailing").Delete();
            });
            var deletedParent = builder.Paragraph(p => { p.Text("test"); });
            var deletedAfter = builder.Paragraph();

            deletedParent.Delete();
            deletedAfter.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(deletedParent.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(expectedText.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(expectedText.Length));
                Assert.That(result.FocusId, Is.EqualTo(expectedText.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(expectedText.Length));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithOutermostActiveParent_WhenNoSiblingsAreActive([Values] CursorEdge edge)
        {
            // Arrange
            builder.Paragraph(p => { p.Text("other-prev"); });
            TextNode deletedText = null!;
            var activeParent = builder.Paragraph(p =>
            {
                p.Text("deleted-before").Delete();
                deletedText = p.Text("target");
                p.Text("deleted-after").Delete();
            });
            builder.Paragraph(p => { p.Text("other-next"); });

            deletedText.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(deletedText.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(activeParent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(activeParent.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithRoot_WhenAllBlocksAreDeleted([Values] CursorEdge edge)
        {
            // Arrange
            TextNode text = null!;
            var deletedParent = builder.Paragraph(p => { text = p.Text("test"); });
            deletedParent.Delete();

            // Act
            var result = CursorResolver.ResolveCursorInfo(
                new CursorTarget(text.Id, edge),
                null,
                null,
                builder.Document);

            // Assert
            Assert.That(result, Is.Not.Null);
            using (Assert.EnterMultipleScope())
            {
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(builder.Root.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(builder.Root.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }
    }
}