using DScratch.Interactions;
using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Interactions.CommandHandlers.Handlers;
using DScratch.Nodes;
using DScratch.Tests.DScratchTests.Interactions.Helpers;
using DScratch.Tests.Helpers;

namespace DScratch.Tests.DScratchTests.Interactions.CommandHandlers;

public class UpdateLinkHandlerTest
{
    private TreeBuilder builder;
    private DScratchService dScratchService;
    private UpdateLinkHandler handler;
    
    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
        var userStateServiceFake = new UserStateServiceFake();
        dScratchService = new DScratchService(
            document: builder.Document, 
            nodeFactory: new DNodeFactory(builder.IdGenerator), 
            userStateService: userStateServiceFake)
        {
            DisableCleanUp = true
        };
        
        handler = new UpdateLinkHandler(dScratchService);
    }

    [Test]
    public void DoesNothing_WithSelection()
    {
        // Arrange
        LinkNode node = null!;
        builder.Paragraph(t =>
        {
            node = t.Link("abc", "dscratch.darki.dev", "_blank");
        });
        
        // Act
        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(node.Id, 1, node.Id, 2);
        var result = handler.Execute(keyPressInfo.CursorInfo!, new UpdateLinkCommand("www.google.com","_self"));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(node.Href, Is.EqualTo("dscratch.darki.dev"));
            Assert.That(node.Target, Is.EqualTo("_blank"));
            Assert.That(result.CursorPosition, Is.Null);
        }
    }

    [Test]
    public void UpdatesAttributesFromGivenLinkNode()
    {
        // Arrange
        LinkNode node = null!;
        builder.Paragraph(t =>
        {
            node = t.Link("abc", "dscratch.darki.dev", "_blank");
        });
        
        // Act
        var result = handler.Execute(new CursorInfo
        {
            AnchorId = node.Id.Value,
            AnchorOffset = 0,
            FocusId = node.Id.Value,
            FocusOffset = 0
        }, new UpdateLinkCommand("www.google.com","_self"));

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(node.Href, Is.EqualTo("www.google.com"));
            Assert.That(node.Target, Is.EqualTo("_self"));
            Assert.That(result.CursorPosition, Is.Null);
        }
    }
}