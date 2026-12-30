using DScratch.Interactions;
using DScratch.Tests.Helpers;
using DScratch.Transactions.Cursor;

namespace DScratch.Tests.DScratchTests.Transactions;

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

    private class BlockElementsSelection : CursorResolverTests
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
                Assert.That(result.Direction, Is.EqualTo(SelectionDirection.None));
                Assert.That(result.AnchorId, Is.EqualTo(parent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(parent.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedBlockRange(
            [Values] CursorEdge anchorEdge,
            [Values] CursorEdge focusEdge,
            [Values(SelectionDirection.Forward, SelectionDirection.Backward)] SelectionDirection direction)
        {
            // Arrange
            var parent = builder.Paragraph(p => { p.Text("hello"); });
            var parent2 = builder.Paragraph(p => { p.Text("world"); });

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
                Assert.That(result.Direction, Is.EqualTo(direction));
                Assert.That(result.AnchorId, Is.EqualTo(parent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(parent2.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }

        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedBlockNodeId_WhenNodeIsDeleted([Values] CursorEdge edge)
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
    }

    private class TextNodeSelection : CursorResolverTests
    {
        [Test]
        public void ResolveCursorInfo_ReturnsCursorInfo_WithExpectedText_(
            [Values] CursorEdge anchorEdge,
            [Values] CursorEdge focusEdge,
            [Values(SelectionDirection.Forward, SelectionDirection.Backward)] SelectionDirection direction)
        {
            // Arrange
            var parent = builder.Paragraph(p => { p.Text("hello"); });
            var parent2 = builder.Paragraph(p => { p.Text("world"); });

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
                Assert.That(result.Direction, Is.EqualTo(direction));
                Assert.That(result.AnchorId, Is.EqualTo(parent.Id.Value));
                Assert.That(result.AnchorOffset, Is.EqualTo(0));
                Assert.That(result.FocusId, Is.EqualTo(parent2.Id.Value));
                Assert.That(result.FocusOffset, Is.EqualTo(0));
            }
        }
    }
}