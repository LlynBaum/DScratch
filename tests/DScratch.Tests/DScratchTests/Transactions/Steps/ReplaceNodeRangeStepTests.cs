using DScratch.Nodes;
using DScratch.Tests.Helpers;
using DScratch.Transactions.Steps;

namespace DScratch.Tests.DScratchTests.Transactions.Steps;

public class ReplaceNodeRangeStepTests
{
    private TreeBuilder builder;
    private TestTransactionFake transactionDummy;
    private INodeFactory nodeFactory;
    
    [SetUp]
    public void Setup()
    {
        builder = new TreeBuilder();
        transactionDummy = new TestTransactionFake(builder.IdGenerator, builder.Document);
        nodeFactory = new DNodeFactory(new TestNodeIdGenerator());
    }
    
    [Test]
    public void ReplaceNodeStep_MakesExpectedChanges()
    {
        // Arrange
        DNode child = null!;
        var origin = builder.TestNode();
        var nodeToReplace = builder.Paragraph(t => child = t.Text("a"));
        var rightOrigin = builder.TestNode();
        
        // Act
        var step = new ReplaceNodeRangeStep(nodeToReplace.Id, rightOrigin.Id, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        step.Execute(transactionDummy, builder.Document);
        
        // Assert
        Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(3));
        Assert.That(builder.Root.ChildNodes[1], Is.TypeOf<HeadingNode>());
        
        Assert.That(builder.Root.ChildNodes[0], Is.EqualTo(origin));
        Assert.That(builder.Root.ChildNodes[2], Is.EqualTo(rightOrigin));

        var testee = (HeadingNode)builder.Root.ChildNodes[1];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(testee.Id, Is.EqualTo(nodeToReplace.Id));
            Assert.That(testee.HeadingLevel, Is.EqualTo(HeadingLevel.Level1));
            Assert.That(testee.Parent, Is.EqualTo(builder.Root));
            Assert.That(testee.Origin, Is.EqualTo(origin.Id));
            Assert.That(testee.RightOrigin, Is.Null);
            Assert.That(testee.ChildNodes, Is.EquivalentTo([child]));
        }
    }
    
    [Test]
    public void DeletesNode_DeletesAllBetweenGivenNode_IncludingStartAndEnd()
    {
        // Arrange
        TextNode textNode1 = null!;
        
        var node1 = builder.Paragraph(t => textNode1 = t.Text("1"));
        var node2 = builder.Paragraph(t => t.Text("2"));
        var node3 = builder.Paragraph(t => t.Text("3"));
        var node4 = builder.Paragraph(t => t.Text("4"));
        var node5 = builder.Paragraph(t => t.Text("5"));
        
        // Act
        var step = new ReplaceNodeRangeStep(node2.Id, node5.Id, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        step.Execute(transactionDummy, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(builder.Root.ChildNodes[0], Is.TypeOf<ParagraphNode>());
            Assert.That(builder.Root.ChildNodes[1], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[2], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[3], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[4], Is.TypeOf<ParagraphNode>());
            
            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                builder.Root.ChildNodes[1],
                builder.Root.ChildNodes[2],
                builder.Root.ChildNodes[3],
            ]));
        }
        
        var testee1 = (HeadingNode)builder.Root.ChildNodes[1];
        using (Assert.EnterMultipleScope())
        {
            Assert.That(testee1.Id, Is.EqualTo(node2.Id));
            Assert.That(testee1.HeadingLevel, Is.EqualTo(HeadingLevel.Level1));
            Assert.That(testee1.Parent, Is.EqualTo(builder.Root));
            Assert.That(testee1.Origin, Is.EqualTo(node1.Id));
            Assert.That(testee1.RightOrigin, Is.Null);
            Assert.That(testee1.ChildNodes, Is.EquivalentTo([textNode1]));
        }
    }
    
    [Test]
    public void DeletesNode_DeletesAllUntilLastChild_WhenNoEndIsGiven()
    {
        // Arrange
        DNode node1 = null!;
        DNode node2 = null!;
        DNode node3 = null!;
        DNode node4 = null!;
        DNode node5 = null!;
        builder.Paragraph(t =>
        {
            node1 = t.TestNode();
            node2 = t.TestNode();
            node3 = t.TestNode();
            node4 = t.TestNode();
            node5 = t.TestNode();
        });
        
        // Act
        var step = new DeleteRangeStep(node2.Id, null);
        step.Execute(transactionFake, builder.Document);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(node1.IsDeleted, Is.False);
            Assert.That(node2.IsDeleted, Is.True);
            Assert.That(node3.IsDeleted, Is.True);
            Assert.That(node4.IsDeleted, Is.True);
            Assert.That(node5.IsDeleted, Is.True);
            
            Assert.That(transactionFake.ChangedNodes, Is.EquivalentTo([node2, node3, node4, node5]));
        }
    }
    
    [Test]
    public void DeletesNode_DeletesAllUntilFirstChild_WhenNoStartIsGiven()
    {
        // Arrange
        DNode node1 = null!;
        DNode node2 = null!;
        DNode node3 = null!;
        DNode node4 = null!;
        DNode node5 = null!;
        builder.Paragraph(t =>
        {
            node1 = t.TestNode();
            node2 = t.TestNode();
            node3 = t.TestNode();
            node4 = t.TestNode();
            node5 = t.TestNode();
        });
        
        // Act
        var step = new DeleteRangeStep(null, node4.Id);
        step.Execute(transactionFake, builder.Document);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(node1.IsDeleted, Is.True);
            Assert.That(node2.IsDeleted, Is.True);
            Assert.That(node3.IsDeleted, Is.True);
            Assert.That(node4.IsDeleted, Is.False);
            Assert.That(node5.IsDeleted, Is.False);
            
            Assert.That(transactionFake.ChangedNodes, Is.EquivalentTo([node1, node2, node3]));
        }
    }
    
    [Test]
    public void DeletesNode_DeletesAllBetweenGivenNode_IncludingStartAndEnd_AndSplitsTextNodes()
    {
        // Arrange
        TextNode startNode = null!;
        TextNode midNode = null!;
        TextNode endNode = null!;
        var parent = builder.Paragraph(t =>
        {
            startNode = t.Text("abc");
            midNode = t.Text("def");
            endNode = t.Text("ghi");
        });
        
        // Act
        var step = new DeleteRangeStep(new NodeId(startNode.Id.Client, startNode.Id.Clock + 1), new NodeId(endNode.Id.Client, endNode.Id.Clock + 2));
        step.Execute(transactionFake, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.IsDeleted, Is.False);
            Assert.That(parent.ChildNodes, Has.Count.EqualTo(5));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0], Is.EqualTo(startNode));
            Assert.That(parent.ChildNodes[2], Is.EqualTo(midNode));
            Assert.That(parent.ChildNodes[3], Is.EqualTo(endNode));
        }
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("bc"));
            
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("def"));
            
            Assert.That(parent.ChildNodes[3].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[3]).TextContent, Is.EqualTo("gh"));
            
            Assert.That(parent.ChildNodes[4].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[4]).TextContent, Is.EqualTo("i"));
        }
        
        Assert.That(transactionFake.ChangedNodes, Is.EquivalentTo(parent.ChildNodes));
    }
    
    [Test]
    public void DeletesNode_DeletesAllNodesInParent_FromGivenStartNode()
    {
        // Arrange
        DNode node1 = null!;
        DNode node2 = null!;
        DNode node3 = null!;
        DNode node4 = null!;
        DNode node5 = null!;
        var parent = builder.Paragraph(t =>
        {
            node1 = t.TestNode();
            node2 = t.TestNode();
            node3 = t.TestNode();
            node4 = t.TestNode();
            node5 = t.TestNode();
        });
        
        // Act
        var step = new DeleteRangeStep(node2.Id, parent.Id);
        step.Execute(transactionFake, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(node1.IsDeleted, Is.False);
            Assert.That(node2.IsDeleted, Is.True);
            Assert.That(node3.IsDeleted, Is.True);
            Assert.That(node4.IsDeleted, Is.True);
            Assert.That(node5.IsDeleted, Is.True);
            
            Assert.That(transactionFake.ChangedNodes, Is.EquivalentTo([node2, node3, node4, node5]));
        }
    }
    [Test]
    public void DeletesNode_DeletesAllNodesInParent_FromGivenEndNode()
    {
        // Arrange
        DNode node1 = null!;
        DNode node2 = null!;
        DNode node3 = null!;
        DNode node4 = null!;
        DNode node5 = null!;
        var parent = builder.Paragraph(t =>
        {
            node1 = t.TestNode();
            node2 = t.TestNode();
            node3 = t.TestNode();
            node4 = t.TestNode();
            node5 = t.TestNode();
        });
        
        // Act
        var step = new DeleteRangeStep(parent.Id, node4.Id);
        step.Execute(transactionFake, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(node1.IsDeleted, Is.True);
            Assert.That(node2.IsDeleted, Is.True);
            Assert.That(node3.IsDeleted, Is.True);
            Assert.That(node4.IsDeleted, Is.False);
            Assert.That(node5.IsDeleted, Is.False);
            
            Assert.That(transactionFake.ChangedNodes, Is.EquivalentTo([node1, node2, node3]));
        }
    }
}