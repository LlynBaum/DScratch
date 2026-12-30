using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Tests.Helpers;
using DScratch.Tests.Helpers.TestNodes;

namespace DScratch.Tests.DScratchTests.Nodes;

public class DNodeExtensionTests
{
    private readonly TreeBuilder treeBuilder = new TreeBuilder();
    
    [Test]
    public void GetTextLength_ReturnsExpectedLength()
    {
        // Arrange
        var testNode = treeBuilder.Paragraph(p =>
        {
            p.Text("abc");
            p.Text("abc").Delete();
            p.Text("abc");
        });
        
        // Act
        var result = testNode.GetTextLength();

        // Assert
        Assert.That(result, Is.EqualTo(6));
    }
}