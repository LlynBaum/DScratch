using DScratch.Interactions;
using DScratch.Tests.Helpers;
using DScratch.Transactions.Cursor;

namespace DScratch.Tests.DScratchTests.Transactions.Cursor;

[TestFixture]
public class CursorInfoHelperTests
{
    private TreeBuilder builder;

    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
    }

    [Test]
    public void DirectionNone_BlockElement_IsCursorTargetStartOfBlock()
    {
        // Arrange
        var node = builder.Paragraph();

        // Act
        var result = CursorInfoHelper.ConvertToCursorTargets(new CursorInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = node.Id,
            AnchorOffset = 69,
            FocusId = new NodeId("blub", 67),
            FocusOffset = 42
        }, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor, Is.Not.Null);
            Assert.That(result.focus, Is.Null);
            Assert.That(result.direction, Is.Null);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor!.Value.NodeId, Is.EqualTo(node.Id));
            Assert.That(result.anchor.Value.Edge, Is.EqualTo(CursorEdge.Start));
        }
    }

    [Test]
    public void DirectionNone_OffsetZero_IsCursorTargetBeforeText()
    {
        // Arrange
        var node = builder.Text("Test");

        // Act
        var result = CursorInfoHelper.ConvertToCursorTargets(new CursorInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = node.Id,
            AnchorOffset = 0,
            FocusId = new NodeId("blub", 67),
            FocusOffset = 42
        }, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor, Is.Not.Null);
            Assert.That(result.focus, Is.Null);
            Assert.That(result.direction, Is.Null);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor!.Value.NodeId, Is.EqualTo(node.Id));
            Assert.That(result.anchor.Value.Edge, Is.EqualTo(CursorEdge.Start));
        }
    }

    [Test]
    public void DirectionNone_OffsetGreaterZero_IsCursorTargetAfterCharacter()
    {
        // Arrange
        var node = builder.Text("Test");

        // Act
        var result = CursorInfoHelper.ConvertToCursorTargets(new CursorInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = node.Id,
            AnchorOffset = 2,
            FocusId = new NodeId("blub", 67),
            FocusOffset = 42
        }, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor, Is.Not.Null);
            Assert.That(result.focus, Is.Null);
            Assert.That(result.direction, Is.Null);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor!.Value.NodeId, Is.EqualTo(new NodeId(node.Id.Client, node.Id.Clock + 1)));
            Assert.That(result.anchor.Value.Edge, Is.EqualTo(CursorEdge.End));
        }
    }
    
    [Test]
    public void DirectionForward_OffsetGreaterZero_IsCursorTargetAfterCharacter()
    {
        // Arrange
        var node = builder.Text("Test");

        // Act
        var result = CursorInfoHelper.ConvertToCursorTargets(new CursorInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = node.Id,
            AnchorOffset = 1,
            FocusId = node.Id,
            FocusOffset = 3
        }, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.anchor, Is.Not.Null);
            Assert.That(result.focus, Is.Not.Null);
            Assert.That(result.direction, Is.Not.Null);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.direction, Is.EqualTo(SelectionDirection.Forward));
            
            Assert.That(result.anchor!.Value.NodeId, Is.EqualTo(node.Id));
            Assert.That(result.anchor.Value.Edge, Is.EqualTo(CursorEdge.End));
            
            Assert.That(result.focus!.Value.NodeId, Is.EqualTo(new NodeId(node.Id.Client, node.Id.Clock + 3)));
            Assert.That(result.focus.Value.Edge, Is.EqualTo(CursorEdge.Start));
        }
    }
}