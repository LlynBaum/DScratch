using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Tests.Helpers;
using DScratch.Transactions.Steps;

namespace DScratch.Tests.DScratchTests.Transactions.Steps;

public class ReplaceNodeRangeStepTests
{
    private TreeBuilder builder;
    private TestTransactionFake transactionDummy;
    private DNodeFactory nodeFactory;
    
    [SetUp]
    public void Setup()
    {
        builder = new TreeBuilder();
        transactionDummy = new TestTransactionFake(builder.IdGenerator, builder.Document);
        nodeFactory = new DNodeFactory(new TestNodeIdGenerator());
    }

    [Test]
    public void ReplacesNode_DoesNothing_WhenStartAndEndAreNull()
    {
        // Act
        var step = new ReplaceNodeRangeStep(null, null, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        var result = step.Execute(transactionDummy, builder.Document);
        
        // Assert
        Assert.That(result, Has.Count.Zero);
        Assert.That(transactionDummy.ChangedNodes, Has.Count.Zero);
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
        Assert.That(builder.Root.ChildNodes[0], Is.EqualTo(origin));
        Assert.That(builder.Root.ChildNodes[2], Is.EqualTo(rightOrigin));
        AssertHeadingNode(builder.Root.ChildNodes[1], nodeToReplace, origin.Id, null, [child]);
    }
    
    [Test]
    public void ReplacesNode_ReplacesAllBetweenGivenNode_IncludingStartAndEnd()
    {
        // Arrange
        TextNode textNode1 = null!;
        TextNode textNode2 = null!;
        TextNode textNode3 = null!;
        TextNode textNode4 = null!;
        TextNode textNode5 = null!;
        
        var node1 = builder.Paragraph(t => textNode1 = t.Text("1"));
        var node2 = builder.Paragraph(t => textNode2 = t.Text("2"));
        var node3 = builder.Paragraph(t => textNode3 = t.Text("3"));
        var node4 = builder.Paragraph(t => textNode4 = t.Text("4"));
        var node5 = builder.Paragraph(t => textNode5 = t.Text("5"));
        
        // Act
        var step = new ReplaceNodeRangeStep(node2.Id, node5.Id, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        step.Execute(transactionDummy, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(5));
            Assert.That(builder.Root.ChildNodes[0], Is.EqualTo(node1));
            Assert.That(builder.Root.ChildNodes[1], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[2], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[3], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[4], Is.EqualTo(node5));
            Assert.That(node1.ChildNodes, Is.EquivalentTo([textNode1]));
            Assert.That(node5.ChildNodes, Is.EquivalentTo([textNode5]));
            
            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                builder.Root.ChildNodes[1],
                builder.Root.ChildNodes[2],
                builder.Root.ChildNodes[3],
            ]));
        }
        
        AssertHeadingNode(builder.Root.ChildNodes[1], node2, node1.Id, null, [textNode2]);
        AssertHeadingNode(builder.Root.ChildNodes[2], node3, node2.Id, null, [textNode3]);
        AssertHeadingNode(builder.Root.ChildNodes[3], node4, node3.Id, null, [textNode4]);
    }
    
    [Test]
    public void ReplacesNode_ReplacesAllUntilLastChild_WhenNoEndIsGiven()
    {
        // Arrange
        TextNode textNode1 = null!;
        TextNode textNode2 = null!;
        TextNode textNode3 = null!;
        TextNode textNode4 = null!;
        TextNode textNode5 = null!;
        
        var node1 = builder.Paragraph(t => textNode1 = t.Text("1"));
        var node2 = builder.Paragraph(t => textNode2 = t.Text("2"));
        var node3 = builder.Paragraph(t => textNode3 = t.Text("3"));
        var node4 = builder.Paragraph(t => textNode4 = t.Text("4"));
        var node5 = builder.Paragraph(t => textNode5 = t.Text("5"));
        
        // Act
        var step = new ReplaceNodeRangeStep(node2.Id, null, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        step.Execute(transactionDummy, builder.Document);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(5));
            Assert.That(builder.Root.ChildNodes[0], Is.EqualTo(node1));
            Assert.That(builder.Root.ChildNodes[1], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[2], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[3], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[4], Is.TypeOf<HeadingNode>());
            Assert.That(node1.ChildNodes, Is.EquivalentTo([textNode1]));
            
            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                builder.Root.ChildNodes[1],
                builder.Root.ChildNodes[2],
                builder.Root.ChildNodes[3],
                builder.Root.ChildNodes[4],
            ]));
        }

        AssertHeadingNode(builder.Root.ChildNodes[1], node2, node1.Id, null, [textNode2]);
        AssertHeadingNode(builder.Root.ChildNodes[2], node3, node2.Id, null, [textNode3]);
        AssertHeadingNode(builder.Root.ChildNodes[3], node4, node3.Id, null, [textNode4]);
        AssertHeadingNode(builder.Root.ChildNodes[4], node5, node4.Id, null, [textNode5]);
    }
    
    [Test]
    public void ReplacesNode_ReplacesAllUntilFirstChild_WhenNoStartIsGiven()
    {
        // Arrange
        TextNode textNode1 = null!;
        TextNode textNode2 = null!;
        TextNode textNode3 = null!;
        TextNode textNode4 = null!;
        TextNode textNode5 = null!;
        
        var node1 = builder.Paragraph(t => textNode1 = t.Text("1"));
        var node2 = builder.Paragraph(t => textNode2 = t.Text("2"));
        var node3 = builder.Paragraph(t => textNode3 = t.Text("3"));
        var node4 = builder.Paragraph(t => textNode4 = t.Text("4"));
        var node5 = builder.Paragraph(t => textNode5 = t.Text("5"));
        
        // Act
        var step = new ReplaceNodeRangeStep(null, node4.Id, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        step.Execute(transactionDummy, builder.Document);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(5));
            Assert.That(builder.Root.ChildNodes[0], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[1], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[2], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[3], Is.EqualTo(node4));
            Assert.That(builder.Root.ChildNodes[4], Is.EqualTo(node5));
            Assert.That(node4.ChildNodes, Is.EquivalentTo([textNode4]));
            Assert.That(node5.ChildNodes, Is.EquivalentTo([textNode5]));
            
            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                builder.Root.ChildNodes[0],
                builder.Root.ChildNodes[1],
                builder.Root.ChildNodes[2],
            ]));
        }

        AssertHeadingNode(builder.Root.ChildNodes[0], node1, null, null, [textNode1]);
        AssertHeadingNode(builder.Root.ChildNodes[1], node2, node1.Id, null, [textNode2]);
        AssertHeadingNode(builder.Root.ChildNodes[2], node3, node2.Id, null, [textNode3]);
    }
    
    [Test]
    public void ReplacesNode_ReplacesAllBetweenGivenNode_IncludingStartAndEnd_AndSplitsTextNodes()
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

        var startReplaceId = new NodeId(startNode.Id.Client, startNode.Id.Clock + 1);
        var endReplaceId = new NodeId(endNode.Id.Client, endNode.Id.Clock + 2);
        
        // Act
        var step = new ReplaceNodeRangeStep(
            startReplaceId,
            endReplaceId,
            n => nodeFactory.LinkFrom((TextLeaf)n, "https://example.com", "_blank"));
        step.Execute(transactionDummy, builder.Document);

        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(5));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0], Is.EqualTo(startNode));
            Assert.That(parent.ChildNodes[0], Is.TypeOf<TextNode>());
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));

            Assert.That(parent.ChildNodes[4], Is.TypeOf<TextNode>());
            Assert.That(((TextNode)parent.ChildNodes[4]).TextContent, Is.EqualTo("i"));
            Assert.That(parent.ChildNodes[4].Id, Is.EqualTo(endReplaceId));
        }

        AssertLinkNode(parent.ChildNodes[1], startReplaceId, parent, startNode.LastId, null, "bc", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[2], midNode.Id, parent, midNode.Origin, null, "def", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[3], endNode.Id, parent, endNode.Origin, endReplaceId, "gh", "https://example.com", "_blank");
        
        Assert.That(transactionDummy.ChangedNodes, Is.SupersetOf(parent.ChildNodes));
    }
    
    [Test]
    public void ReplacesNode_ReplacesAllNodesInParent_FromGivenStartNode()
    {
        // Arrange
        TextNode node1 = null!;
        TextNode node2 = null!;
        TextNode node3 = null!;
        TextNode node4 = null!;
        TextNode node5 = null!;
        var parent = builder.Paragraph(t =>
        {
            node1 = t.Text("1");
            node2 = t.Text("2");
            node3 = t.Text("3");
            node4 = t.Text("4");
            node5 = t.Text("5");
        });
        
        // Act
        var step = new ReplaceNodeRangeStep(node2.Id, parent.Id, n => nodeFactory.LinkFrom((TextLeaf)n, "https://example.com", "_blank"));
        step.Execute(transactionDummy, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes, Has.Count.EqualTo(5));
            Assert.That(parent.ChildNodes[0], Is.EqualTo(node1));
            Assert.That(parent.ChildNodes[1], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[2], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[3], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[4], Is.TypeOf<LinkNode>());
            
            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                parent.ChildNodes[1],
                parent.ChildNodes[2],
                parent.ChildNodes[3],
                parent.ChildNodes[4],
            ]));
        }

        AssertLinkNode(parent.ChildNodes[1], node2.Id, parent, node1.LastId, null, "2", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[2], node3.Id, parent, node2.LastId, null, "3", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[3], node4.Id, parent, node3.LastId, null, "4", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[4], node5.Id, parent, node4.LastId, null, "5", "https://example.com", "_blank");
    }
    
    [Test]
    public void ReplacesNode_ReplacesAllNodesInParent_FromGivenEndNode()
    {
        // Arrange
        TextNode node1 = null!;
        TextNode node2 = null!;
        TextNode node3 = null!;
        TextNode node4 = null!;
        TextNode node5 = null!;
        var parent = builder.Paragraph(t =>
        {
            node1 = t.Text("1");
            node2 = t.Text("2");
            node3 = t.Text("3");
            node4 = t.Text("4");
            node5 = t.Text("5");
        });
        
        // Act
        var step = new ReplaceNodeRangeStep(parent.Id, node4.Id, n => nodeFactory.LinkFrom((TextLeaf)n, "https://example.com", "_blank"));
        step.Execute(transactionDummy, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes, Has.Count.EqualTo(5));
            Assert.That(parent.ChildNodes[0], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[1], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[2], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[3], Is.EqualTo(node4));
            Assert.That(parent.ChildNodes[4], Is.EqualTo(node5));
            
            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                parent.ChildNodes[0],
                parent.ChildNodes[1],
                parent.ChildNodes[2],
            ]));
        }

        AssertLinkNode(parent.ChildNodes[0], node1.Id, parent, null, null, "1", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[1], node2.Id, parent, node1.LastId, null, "2", "https://example.com", "_blank");
        AssertLinkNode(parent.ChildNodes[2], node3.Id, parent, node2.LastId, null, "3", "https://example.com", "_blank");
    }

    [Test]
    public void ReplacesNode_SkipsDeletedNodes()
    {
        // Arrange
        TextNode textNode1 = null!;
        TextNode textNode2 = null!;
        TextNode textNode3 = null!;

        var node1 = builder.Paragraph(t => textNode1 = t.Text("1"));
        var node2 = builder.Paragraph(t => textNode2 = t.Text("2"));
        node2.Delete();
        var node3 = builder.Paragraph(t => textNode3 = t.Text("3"));

        // Act
        var step = new ReplaceNodeRangeStep(node1.Id, null, n => nodeFactory.HeadingFrom(n, HeadingLevel.Level1));
        step.Execute(transactionDummy, builder.Document);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(3));
            Assert.That(builder.Root.ChildNodes[0], Is.TypeOf<HeadingNode>());
            Assert.That(builder.Root.ChildNodes[1], Is.EqualTo(node2));
            Assert.That(builder.Root.ChildNodes[2], Is.TypeOf<HeadingNode>());
            Assert.That(node2.ChildNodes, Is.EquivalentTo([textNode2]));

            Assert.That(transactionDummy.ChangedNodes, Is.EquivalentTo([
                builder.Root.ChildNodes[0],
                builder.Root.ChildNodes[2],
            ]));
        }

        AssertHeadingNode(builder.Root.ChildNodes[0], node1, null, null, [textNode1]);
        AssertHeadingNode(builder.Root.ChildNodes[2], node3, node2.Id, null, [textNode3]);
    }

    private void AssertHeadingNode(
        DNode actual,
        DNode original,
        NodeId? expectedOrigin,
        NodeId? expectedRightOrigin,
        DNode[] expectedChildren)
    {
        Assert.That(actual, Is.TypeOf<HeadingNode>());
        var heading = (HeadingNode)actual;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(heading.Id, Is.EqualTo(original.Id));
            Assert.That(heading.HeadingLevel, Is.EqualTo(HeadingLevel.Level1));
            Assert.That(heading.Parent, Is.EqualTo(builder.Root));
            Assert.That(heading.Origin, Is.EqualTo(expectedOrigin));
            Assert.That(heading.RightOrigin, Is.EqualTo(expectedRightOrigin));
            Assert.That(heading.ChildNodes, Is.EquivalentTo(expectedChildren));
            Assert.That(builder.Document.FindNode(original.Id), Is.EqualTo(heading));
            foreach (var child in expectedChildren)
            {
                Assert.That(child.Parent, Is.EqualTo(heading));
            }
        }
    }

    private void AssertLinkNode(
        DNode actual,
        NodeId expectedId,
        BlockNode expectedParent,
        NodeId? expectedOrigin,
        NodeId? expectedRightOrigin,
        string expectedText,
        string expectedHref,
        string expectedTarget)
    {
        Assert.That(actual, Is.TypeOf<LinkNode>());
        var link = (LinkNode)actual;
        using (Assert.EnterMultipleScope())
        {
            Assert.That(link.Id, Is.EqualTo(expectedId));
            Assert.That(link.Parent, Is.EqualTo(expectedParent));
            Assert.That(link.Origin, Is.EqualTo(expectedOrigin));
            Assert.That(link.RightOrigin, Is.EqualTo(expectedRightOrigin));
            Assert.That(link.TextContent, Is.EqualTo(expectedText));
            Assert.That(link.Href, Is.EqualTo(expectedHref));
            Assert.That(link.Target, Is.EqualTo(expectedTarget));
            Assert.That(builder.Document.FindNode(expectedId), Is.EqualTo(link));
        }
    }
}