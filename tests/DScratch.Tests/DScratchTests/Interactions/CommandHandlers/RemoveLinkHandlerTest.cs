using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Interactions.CommandHandlers.Handlers;
using DScratch.Interactions.UserStates;
using DScratch.Nodes;
using DScratch.Tests.DScratchTests.Interactions.Helpers;
using DScratch.Tests.Helpers;

namespace DScratch.Tests.DScratchTests.Interactions.CommandHandlers;

public class RemoveLinkHandlerTest
{
    private TreeBuilder builder;
    private DScratchService dScratchService;
    private RemoveLinkHandler handler;
    
    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
        dScratchService = new DScratchService(
            document: builder.Document, 
            nodeFactory: new DNodeFactory(builder.IdGenerator), 
            userStateService: new UserStateService()) { DisableCleanUp = true };
        
        handler = new RemoveLinkHandler(dScratchService);
    }

    [Test]
    public void DoesNothing_WhenSelectionDirectionIsNotNone()
    {
        // Arrange
        var parent = builder.Paragraph(t =>
        {
            t.Link("abc", "");
        });
        
        // Act
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(parent.FirstChild!.Id, 1, 2);
        var result = handler.Execute(keyPressInfo.CursorInfo!, new RemoveLinkCommand());
        
        // Assert
        Assert.That(result.IsEmpty, Is.True);
        Assert.That(parent.FirstChild, Is.TypeOf<LinkNode>());
    }
    
    [Test]
    public void DoesNothing_WhenSelectionIsNotInALink()
    {
        // Arrange
        var parent = builder.Paragraph(t =>
        {
            t.Text("abc");
        });
        
        // Act
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfoDirectionNone(parent.FirstChild!.Id, 1);
        var result = handler.Execute(keyPressInfo.CursorInfo!, new RemoveLinkCommand());
        
        // Assert
        Assert.That(result.IsEmpty, Is.True);
    }
    
    [Test]
    public void ReplacesLink_WithATextNode_AndKeepsTextContent()
    {
        // Arrange
        var parent = builder.Paragraph(t =>
        {
            t.Link("abcdef", "dscratch.darki.dev");
        });
        
        // Act
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfoDirectionNone(parent.FirstChild!.Id, 1);
        var result = handler.Execute(keyPressInfo.CursorInfo!, new RemoveLinkCommand());
        
        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(1));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0], Is.TypeOf<TextNode>());
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);

            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("abcdef"));
        }

        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }
    
    [Test]
    public void ReplacesAllSiblingLink_WithATextNode_AndKeepsTextContent()
    {
        // Arrange
        var parent = builder.Paragraph(t =>
        {
            t.Link("ab", "dscratch.darki.dev");
            t.Link("cd", "dscratch.darki.dev");
            t.Link("ef", "dscratch.darki.dev");
        });
        
        // Act
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfoDirectionNone(parent.ChildNodes[1].Id, 1);
        var result = handler.Execute(keyPressInfo.CursorInfo!, new RemoveLinkCommand());
        
        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0], Is.TypeOf<TextNode>());
            Assert.That(parent.ChildNodes[1], Is.TypeOf<TextNode>());
            Assert.That(parent.ChildNodes[2], Is.TypeOf<TextNode>());
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.False);
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.False);

            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("ab"));
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("cd"));
            Assert.That(((TextNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("ef"));
        }

        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }
    
    [Test]
    public void ReplaceLinkFromText_AndIgnoresLinksWithDifferentValues()
    {
        // Arrange
        var parent = builder.Paragraph(t =>
        {
            t.Link("ab", "dscratch.darki.dev", "_blank");
            t.Link("cd", "dscratch.darki.dev");
            t.Link("ef", "dscratch.darki.com");
        });
        
        // Act
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfoDirectionNone(parent.ChildNodes[1].Id, 1);
        var result = handler.Execute(keyPressInfo.CursorInfo!, new RemoveLinkCommand());
        
        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(3));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0], Is.TypeOf<LinkNode>());
            Assert.That(parent.ChildNodes[1], Is.TypeOf<TextNode>());
            Assert.That(parent.ChildNodes[2], Is.TypeOf<LinkNode>());
        }

        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].IsDeleted, Is.False);
            Assert.That(parent.ChildNodes[1].IsDeleted, Is.False);
            Assert.That(parent.ChildNodes[2].IsDeleted, Is.False);

            Assert.That(((LinkNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("ab"));
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("cd"));
            Assert.That(((LinkNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("ef"));
        }

        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }
}