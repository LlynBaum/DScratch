using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Tests.Helpers;

namespace DScratch.Tests.DScratchTests.Nodes;

public class TextLeafTests
{
    private TreeBuilder builder;

    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
    }

    [Test]
    public void Length_ReturnsLengthCombines_FromNotDeletedChildNodes()
    {
        // Arrange
        var testNode = builder.Text("abc");
        
        // Act
        var result = testNode.Length;

        // Assert
        Assert.That(result, Is.EqualTo(3));
    }
    
    [Test]
    public void LastId_ReturnsIdOfLastImplicitChild()
    {
        // Arrange
        var testNode = builder.Text("abc");

        // Act & Assert
        Assert.That(testNode.Id.Clock, Is.EqualTo(0));
        Assert.That(testNode.LastId.Clock, Is.EqualTo(2));
        Assert.That(testNode.LastId.Client, Is.EqualTo(testNode.Id.Client));
    }
    
    [Test]
    public void LastId_ReturnsId_WhenLengthIsZero()
    {
        // Arrange
        var testNode = builder.Text("a");

        // Act & Assert
        Assert.That(testNode.Id.Clock, Is.EqualTo(0));
        Assert.That(testNode.LastId.Clock, Is.EqualTo(0));
        Assert.That(testNode.LastId.Client, Is.EqualTo(testNode.Id.Client));
    }
    
    [Test]
    public void Split_CreatesExpectedNode()
    {
        // Arrange
        var parent = builder
            .Paragraph(t =>
            {
                t.Text("a");
                t.Text("abc");
                t.Text("a");
            });
        
        var textNode = (TextNode)parent.ChildNodes[1];
        textNode.SetMark(MarkKey.FontWeight, "bold");
        
        // Act
        var result = textNode.Split(1);

        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(4));
        Assert.That(result, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result.Id.Clock, Is.EqualTo(textNode.Id.Clock + 1));

            Assert.That(textNode.Length, Is.EqualTo(1));
            Assert.That(result.Length, Is.EqualTo(2));

            Assert.That(textNode.TextContent, Is.EqualTo("a"));
            Assert.That(result.TextContent, Is.EqualTo("bc"));

            Assert.That(textNode.Parent, Is.EqualTo(parent));
            Assert.That(result.Parent, Is.EqualTo(parent));

            Assert.That(parent.FirstChild!.Origin, Is.Null);
            Assert.That(parent.FirstChild.RightOrigin, Is.Null);
            
            Assert.That(textNode.Origin, Is.EqualTo(parent.FirstChild.Id));
            Assert.That(textNode.RightOrigin, Is.EqualTo(result.Id));
            Assert.That(result.Origin, Is.EqualTo(textNode.LastId));
            Assert.That(result.RightOrigin, Is.Null);
            
            Assert.That(parent.LastChild!.Origin, Is.EqualTo(result.LastId));
            Assert.That(parent.LastChild.RightOrigin, Is.Null);
            
            Assert.That(textNode.Marks, Is.EqualTo(result.Marks));
        }
    }
    
    [Test]
    public void Split_CreatesExpectedNode_WhenSplittingAtOffsetZero()
    {
        // Arrange
        var testNode = builder
            .Paragraph(t =>
            {
                t.Text("a");
                t.Text("abc");
                t.Text("a");
            });
        
        var textNode = (TextNode)testNode.ChildNodes[1];
        
        // Act
        var result = textNode.Split(0);

        // Assert
        Assert.That(testNode.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result?.Id.Clock, Is.EqualTo(2));
            Assert.That(textNode.TextContent, Is.EqualTo("abc"));
        }
    }
    
    [Test]
    public void Split_CreatesExpectedNode_WhenSplittingAtOffsetEqualToLength()
    {
        // Arrange
        TextNode textNode = null!;
        var testNode = builder
            .Paragraph(t =>
            {
                t.Text("a");
                textNode = t.Text("abc");
                t.Text("a");
            });
        
        // Act
        var result = textNode.Split(3);

        // Assert
        Assert.That(testNode.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.Null);
            Assert.That(textNode.TextContent, Is.EqualTo("abc"));
        }
    }
}