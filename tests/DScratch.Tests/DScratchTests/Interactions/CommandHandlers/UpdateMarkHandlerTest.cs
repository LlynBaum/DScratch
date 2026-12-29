using DScratch.Interactions;
using DScratch.Interactions.CommandHandlers.Handlers;
using DScratch.Interactions.UserStates;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Tests.DScratchTests.Interactions.Helpers;
using DScratch.Tests.Helpers;
using DScratch.Transactions;

namespace DScratch.Tests.DScratchTests.Interactions.CommandHandlers;

[TestFixture]
public class UpdateMarkHandlerTest
{
    private TreeBuilder builder;
    private DScratchService dScratchService;
    private UserStateServiceFake userStateServiceFake;
    private UpdateMarkHandler handler;
    
    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
        userStateServiceFake = new UserStateServiceFake();
        dScratchService = new DScratchService(
            document: builder.Document, 
            nodeFactory: new DNodeFactory(builder.IdGenerator), 
            userStateService: userStateServiceFake)
        {
            DisableCleanUp = true
        };
        
        handler = new UpdateMarkHandler(dScratchService, userStateServiceFake);
    }
    
    [Test]
    public void EmptyBlocks_CallsExecuteOnCommand_WithBlocksAsNodes()
    {
        // Arrange
        var command = new SpyCommand();
        var block = builder.Paragraph();
            
        // Act
        var result = handler.Execute(KeyPressInfoHelper.GetKeyPressInfoDirectionNone(block.Id, 0).CursorInfo!, command);
            
        // Assert
        command.AssertExecutedCalls([(block.Id, null)]);
        Assert.That(result.CursorPosition, Is.Null);
    }
    
    [Test]
    public void SelectionRange_CallsExecuteOnCommand_WithNodeInGivenSelectionOfSiblingNodes()
    {
        // Arrange
        var command = new SpyCommand();
        
        TextNode start = null!;
        TextNode end = null!;
        var parent = builder.Paragraph(t =>
        {
            start = t.Text("ab");
            end = t.Text("cd");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(end.Id, 1, start.Id, 1, SelectionDirection.Backward);

        // Act
        var result = handler.Execute(keyPressInfo.CursorInfo!, command);

        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes, Has.Count.EqualTo(2));
        }

        command.AssertExecutedCalls([
            (
                new NodeId(start.Id.Client, start.Id.Clock + 1), 
                new NodeId(end.Id.Client, end.Id.Clock + 1)
            ),
        ]);
        
        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }
    
    [Test]
    public void SelectionRange_CallsExecuteOnCommand_WithNodeInGivenSelection()
    {
        // Arrange
        var command = new SpyCommand();
        
        TextNode start = null!;
        TextNode end = null!;
        var parent = builder.Paragraph(t =>
        {
            start = t.Text("ab");
            t.Text("cd");
            end = t.Text("ef");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 0, end.Id, 2);

        // Act
        var result = handler.Execute(keyPressInfo.CursorInfo!, command);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes, Has.Count.EqualTo(3));
        }

        command.AssertExecutedCalls([(start.Id, parent.Id)]);

        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }

    [Test]
    public void SelectionDirectionNone_CallsAddPendingOnCommand()
    {
        // Arrange
        var command = new SpyCommand();
            
        TextNode textNode = null!;
        builder.Paragraph(t =>
        {
            textNode = t.Text("a");
        });
            
        // Act
        var result = handler.Execute(KeyPressInfoHelper.GetKeyPressInfoDirectionNone(textNode.Id, 0).CursorInfo!, command);
            
        // Assert
        Assert.That(command.AddPendingCalled, Is.True);
        command.AssertNoExecuteCalls();
        Assert.That(result.CursorPosition, Is.Null);
    }

    [Test]
    public void SelectionRange_CallsExecuteOnCommand_WithNodeInGivenSelectionOverDifferentBlocks()
    {
        // Arrange
        var command = new SpyCommand();
        
        TextNode start = null!;
        TextNode end = null!;
        var parent1 = builder.Paragraph(t =>
        {
            start = t.Text("abc");
            t.Text("def");
        });
        var parent2 = builder.Paragraph(t =>
        {
            t.Text("x");
        });
        var parent3 = builder.Paragraph(t =>
        {
            t.Text("x");
        });
        var parent4 = builder.Paragraph(t =>
        {
            t.Text("123");
            end = t.Text("456");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 2, end.Id, 1);
        
        // Act
        var result = handler.Execute(keyPressInfo.CursorInfo!, command);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(command.AddPendingCalled, Is.False);
            Assert.That(parent1.ChildNodes, Has.Count.EqualTo(2));
            Assert.That(parent2.ChildNodes, Has.Count.EqualTo(1));
            Assert.That(parent3.ChildNodes, Has.Count.EqualTo(1));
            Assert.That(parent4.ChildNodes, Has.Count.EqualTo(2));
        }
        
        command.AssertExecutedCalls([
            (new NodeId(start.Id.Client, start.Id.Clock + 2), null),
            (parent2.Id, parent4.Id),
            (null, new NodeId(end.Id.Client, end.Id.Clock + 1)),
        ]);
        
        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }
    
    [Test]
    public void SelectionAllText_OverDifferentBlocks_AppliesMarksToAllText()
    {
        // Arrange
        var command = new SpyCommand();
        
        TextNode start = null!;
        TextNode end = null!;
        var parent1 = builder.Paragraph(t =>
        {
            start = t.Text("123");
        });
        var parent2 = builder.Paragraph(t =>
        {
            t.Text("x");
        });
        var parent3 = builder.Paragraph(t =>
        {
            end = t.Text("456");
        });

        var keyPressInfo = KeyPressInfoHelper.GetKeyPressInfo(start.Id, 0, end.Id, 3);
        
        // Act
        var result = handler.Execute(keyPressInfo.CursorInfo!, command);
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            Assert.That(command.AddPendingCalled, Is.False);
            Assert.That(parent1.ChildNodes, Has.Count.EqualTo(1));
            Assert.That(parent2.ChildNodes, Has.Count.EqualTo(1));
            Assert.That(parent3.ChildNodes, Has.Count.EqualTo(1));
        }
        
        command.AssertExecutedCalls([
            (start.Id, null),
            (parent2.Id, parent3.Id),
            (end.Id, null),
        ]);
        
        AssertHelper.ThatCursorPositionEqualTo(result.CursorPosition, keyPressInfo.CursorInfo!);
    }

    private class SpyCommand : IMarkCommand
    {
        public bool AddPendingCalled { get; private set; } = false;

        private readonly List<(NodeId? start, NodeId? end)> executeCall = [];

        public void Execute(ITransaction transaction, DNode anchor, NodeId? start, NodeId? end)
        {
            executeCall.Add((start, end));
        }

        public void AddPending(IUserStateService userStateService)
        {
            AddPendingCalled = true;
        }

        public void AssertExecutedCalls(IEnumerable<(NodeId? start, NodeId? end)> expected)
        {
            Assert.That(executeCall, Is.EquivalentTo(expected));
        }

        public void AssertNoExecuteCalls()
        {
            Assert.That(executeCall, Is.Empty);
        }
    }
}