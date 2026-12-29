using DScratch.Interactions;
using DScratch.Interactions.EventHandlers.Common;
using DScratch.Interactions.UserStates;
using DScratch.Nodes;
using DScratch.Tests.DScratchTests.Interactions.Helpers;
using DScratch.Tests.Helpers;
using DScratch.Transactions;

namespace DScratch.Tests.DScratchTests.Interactions.EventHandlers.Common;

public class DeleteSelectionTests
{
    private TreeBuilder builder;
    private DTransaction transaction;
    private EventHandlerContext eventHandlerContext;

    [SetUp]
    public void SetUp()
    {
        eventHandlerContext = new EventHandlerContext();
        builder = new TreeBuilder();
        transaction = new DTransaction(
            document: builder.Document, 
            nodeFactory: new DNodeFactory(builder.IdGenerator),
            userStateService: new UserStateService(), 
            disableCleanUp: true);
    }

    [Test]
    public void DeletesExpectedNode_WithSameParent_SingleCharNodes()
    {
        // Arrange
        DNode anchor = null!;
        DNode start = null!;
        DNode end = null!;
        var parent = builder.TestBlockElementNode(t =>
        {
            anchor = t.Text("a");
            start = t.Text("b");
            t.Text("c");
            end = t.Text("d");
            t.Text("e");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 0, end.Id, 0);
        
        // Act
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        transaction.Commit();

        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(5));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.True);
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.True);
            Assert.That(parent.ChildNodes[3].IsDeleted, Is.False);
            Assert.That(parent.ChildNodes[4].IsDeleted, Is.False);
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(anchor));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(anchor.Id));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(start));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(start.Id));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(parent));
        }
    }
    
    [Test]
    public void DeletesExpectedNode_WithSameParent_OneTextNodes()
    {
        // Arrange
        DNode node = null!;
        var parent = builder.TestBlockElementNode(t =>
        {
            node = t.Text("abcd");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(node.Id, 1, node.Id, 3);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(parent.ChildNodes[0]));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(parent.ChildNodes[0].Id));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(parent.ChildNodes[0]));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(new NodeId(parent.ChildNodes[0].Id.Client, parent.ChildNodes[0].Id.Clock + 1)));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(parent));
        }
        
        // Act 2
        transaction.Commit();
        
        // Assert 2
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("bc"));
            
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("d"));
        }
    }
    
    [Test]
    public void DeletesExpectedNode_WithSameParent_SingleCharOneTextNode()
    {
        // Arrange
        DNode start = null!;
        DNode end = null!;
        var parent = builder.TestBlockElementNode(t =>
        {
            start = t.Text("a");
            end = t.Text("b");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 0, end.Id, 0);
        
        // Act
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        transaction.Commit();

        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(2));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("b"));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.Null);
            Assert.That(eventHandlerContext.AnchorNodeId, Is.Null);
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(parent.ChildNodes[0]));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(parent.ChildNodes[0].Id));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(parent));
        }
    }
    
    [Test]
    public void DeletesExpectedNode_WithSameParent_TwoCharsMidSplit()
    {
        // Arrange
        DNode start = null!;
        DNode end = null!;
        var parent = builder.TestBlockElementNode(t =>
        {
            start = t.Text("ab");
            end = t.Text("cd");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 1, end.Id, 1);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(parent.ChildNodes[0]));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(parent.ChildNodes[0].Id));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(parent.ChildNodes[0]));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(parent.ChildNodes[0].LastId));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(parent));
        }
        
        // Act 2
        transaction.Commit();

        // Assert 2
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(4));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("b"));
            
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("c"));
            
            Assert.That(parent.ChildNodes[3].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[3]).TextContent, Is.EqualTo("d"));
        }
    }
    
    [Test]
    public void DeletesExpectedNode_WithSameParent()
    {
        // Arrange
        DNode start = null!;
        DNode end = null!;
        var parent = builder.TestBlockElementNode(t =>
        {
            t.Text("a");
            start = t.Text("bc");
            t.Text("d");
            end = t.Text("ef");
            t.Text("g");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 1, end.Id, 1);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(parent.ChildNodes[1]));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(parent.ChildNodes[1].Id));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(parent.ChildNodes[1]));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(parent.ChildNodes[1].LastId));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(parent));
        }
        
        // Act 2 
        transaction.Commit();

        // Assert 2
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(7));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("b"));
            
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("c"));
            
            Assert.That(parent.ChildNodes[3].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[3]).TextContent, Is.EqualTo("d"));
            
            Assert.That(parent.ChildNodes[4].IsDeleted, Is.True);
            Assert.That(((TextNode)parent.ChildNodes[4]).TextContent, Is.EqualTo("e"));
            
            Assert.That(parent.ChildNodes[5].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[5]).TextContent, Is.EqualTo("f"));
            
            Assert.That(parent.ChildNodes[6].IsDeleted, Is.False);
            Assert.That(((TextNode)parent.ChildNodes[6]).TextContent, Is.EqualTo("g"));
        }
    }
    
    [Test]
    public void DeletesExpectedNode_WithDifferentParent()
    {
        // Arrange
        DNode start = null!;
        DNode end = null!;
        var startParent = builder.TestBlockElementNode(t =>
        {
            t.Text("a");
            start = t.Text("bc");
            t.Text("d");
        });
        var midParent = builder.TestBlockElementNode(t =>
        {
            t.Text("e");
        });
        var endParent = builder.TestBlockElementNode(t =>
        {
            t.Text("f");
            end = t.Text("gh");
            t.Text("i");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 1, end.Id, 1);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(startParent.ChildNodes[1]));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(startParent.ChildNodes[1].Id));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(startParent.ChildNodes[1]));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(startParent.ChildNodes[1].LastId));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(startParent));
        }
        
        // Act 2
        transaction.Commit();
        
        builder.Print();

        // Assert 2
        Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(startParent.IsDeleted, Is.False);
            Assert.That(midParent.IsDeleted, Is.True);
            Assert.That(endParent.IsDeleted, Is.True);
            
            Assert.That(startParent.ChildNodes, Has.Count.EqualTo(6));
            Assert.That(midParent.ChildNodes, Has.Count.EqualTo(1));
            Assert.That(endParent.ChildNodes, Has.Count.EqualTo(2));
        }
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(startParent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(startParent.ChildNodes[1].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[1]).TextContent, Is.EqualTo("b"));
            
            Assert.That(startParent.ChildNodes[2].IsDeleted, Is.True);
            Assert.That(((TextNode)startParent.ChildNodes[2]).TextContent, Is.EqualTo("c"));
            
            Assert.That(startParent.ChildNodes[3].IsDeleted, Is.True);
            Assert.That(((TextNode)startParent.ChildNodes[3]).TextContent, Is.EqualTo("d"));
            
            Assert.That(startParent.ChildNodes[4].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[4]).TextContent, Is.EqualTo("h"));
            
            Assert.That(startParent.ChildNodes[5].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[5]).TextContent, Is.EqualTo("i"));
            
            Assert.That(((TextNode)endParent.ChildNodes[0]).TextContent, Is.EqualTo("f"));
            Assert.That(((TextNode)endParent.ChildNodes[1]).TextContent, Is.EqualTo("g"));
        }
    }
    
    [Test]
    public void DeletesExpectedNode_WithDifferentParent_Backwards()
    {
        // Arrange
        DNode start = null!;
        DNode end = null!;
        var startParent = builder.TestBlockElementNode(t =>
        {
            t.Text("a");
            start = t.Text("bc");
            t.Text("d");
        });
        var midParent = builder.TestBlockElementNode(t =>
        {
            t.Text("e");
        });
        var endParent = builder.TestBlockElementNode(t =>
        {
            t.Text("f");
            end = t.Text("gh");
            t.Text("i");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(end.Id, 1, start.Id, 1, SelectionDirection.Backward);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(startParent.ChildNodes[1]));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(startParent.ChildNodes[1].Id));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(startParent.ChildNodes[1]));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(startParent.ChildNodes[1].LastId));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(startParent));
        }
        
        // Act 2
        transaction.Commit();

        // Assert 2
        Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(startParent.IsDeleted, Is.False);
            Assert.That(midParent.IsDeleted, Is.True);
            Assert.That(endParent.IsDeleted, Is.True);
            
            Assert.That(startParent.ChildNodes, Has.Count.EqualTo(6));
            Assert.That(midParent.ChildNodes, Has.Count.EqualTo(1));
            Assert.That(endParent.ChildNodes, Has.Count.EqualTo(2));
        }
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(startParent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            
            Assert.That(startParent.ChildNodes[1].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[1]).TextContent, Is.EqualTo("b"));
            
            Assert.That(startParent.ChildNodes[2].IsDeleted, Is.True);
            Assert.That(((TextNode)startParent.ChildNodes[2]).TextContent, Is.EqualTo("c"));
            
            Assert.That(startParent.ChildNodes[3].IsDeleted, Is.True);
            Assert.That(((TextNode)startParent.ChildNodes[3]).TextContent, Is.EqualTo("d"));
            
            Assert.That(startParent.ChildNodes[4].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[4]).TextContent, Is.EqualTo("h"));
            
            Assert.That(startParent.ChildNodes[5].IsDeleted, Is.False);
            Assert.That(((TextNode)startParent.ChildNodes[5]).TextContent, Is.EqualTo("i"));
            
            Assert.That(endParent.ChildNodes[0].IsDeleted, Is.True);
            Assert.That(((TextNode)endParent.ChildNodes[0]).TextContent, Is.EqualTo("f"));
            
            Assert.That(endParent.ChildNodes[1].IsDeleted, Is.True);
            Assert.That(((TextNode)endParent.ChildNodes[1]).TextContent, Is.EqualTo("g"));
        }
    }

    [Test]
    public void DeleteParagraphs_WhenSelectingAllParagraphs()
    {
        // Arrange
        var startParent = builder.TestBlockElementNode(t =>
        {
            t.Text("a");
            t.Text("bc");
            t.Text("d");
        });
        var midParent = builder.TestBlockElementNode(t =>
        {
            t.Text("e");
        });
        var endParent = builder.TestBlockElementNode(t =>
        {
            t.Text("f");
            t.Text("gh");
            t.Text("i");
        });
        
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(startParent.FirstChild!.Id, 0, endParent.LastChild!.LastId, 1);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.Null);
            Assert.That(eventHandlerContext.AnchorNodeId, Is.Null);
            Assert.That(eventHandlerContext.RightAnchorNode, Is.EqualTo(startParent.FirstChild));
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.EqualTo(startParent.FirstChild.Id));
            Assert.That(eventHandlerContext.GetParent(), Is.EqualTo(startParent));
        }
        
        // Act 2
        transaction.Commit();

        // Assert 2
        Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(startParent.IsDeleted, Is.False);
            Assert.That(midParent.IsDeleted, Is.True);
            Assert.That(endParent.IsDeleted, Is.True);
            
            Assert.That(startParent.ChildNodes[0].IsDeleted, Is.True);
            Assert.That(startParent.ChildNodes[1].IsDeleted, Is.True);
            Assert.That(startParent.ChildNodes[2].IsDeleted, Is.True);
        }
    }
    
    
    [Test]
    public void DeleteText_WhenSelectingStartsAtEndOfParagraph()
    {
        // Arrange
        var startParent = builder.TestBlockElementNode(t =>
        {
            t.Text("First Line");
        });
        var endParent = builder.TestBlockElementNode(t =>
        {
            t.Text("Second Line");
        });
        
        // Anchor after 'Line', Focus after 'Second '
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(startParent.FirstChild!.Id, 10, endParent.LastChild!.Id, 7);
        
        // Act 1
        DeleteSelection.Handle(keyPressInfo.CursorInfo!, transaction, eventHandlerContext);
        
        // Assert 1
        using (Assert.EnterMultipleScope())
        {
            Assert.That(eventHandlerContext.AnchorNode, Is.EqualTo(startParent.LastChild));
            Assert.That(eventHandlerContext.AnchorNodeId, Is.EqualTo(startParent.LastChild!.LastId));
            Assert.That(eventHandlerContext.RightAnchorNode, Is.Null);
            Assert.That(eventHandlerContext.RightAnchorNodeId, Is.Null);
        }
        
        // Act 2
        transaction.Commit();

        // Assert 2
        Assert.That(builder.Root.ChildNodes, Has.Count.EqualTo(2));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(startParent.IsDeleted, Is.False);
            Assert.That(endParent.IsDeleted, Is.True);
            
            Assert.That(startParent.ChildNodes, Has.Count.EqualTo(2));
            Assert.That(endParent.ChildNodes, Has.Count.EqualTo(1));
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(((TextNode)startParent.ChildNodes[0]).TextContent, Is.EqualTo("First Line"));
            Assert.That(((TextNode)startParent.ChildNodes[1]).TextContent, Is.EqualTo("Line"));
            
            Assert.That(((TextNode)endParent.ChildNodes[0]).TextContent, Is.EqualTo("Second "));
        }
    }
}