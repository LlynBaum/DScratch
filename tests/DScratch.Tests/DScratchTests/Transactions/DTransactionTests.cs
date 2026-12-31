using DScratch.Interactions.UserStates;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Tests.Helpers;
using DScratch.Tests.Helpers.TestNodes;
using DScratch.Transactions;
using DScratch.Transactions.Steps;

namespace DScratch.Tests.DScratchTests.Transactions;

[TestFixture]
public class DTransactionTests
{
    private TreeBuilder builder;
    private UserStateService userStateService;
    private DTransaction transaction;

    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
        userStateService = new UserStateService();
        transaction = new DTransaction(builder.Document, new DNodeFactory(builder.IdGenerator), userStateService, true);
    }

    [Test]
    public void Commit()
    {
        var testStep = new TestStep();
        ((List<IStep>)transaction.Steps).Add(testStep);
        
        // Act
        var result = transaction.Commit();
        
        // Assert
        using (Assert.EnterMultipleScope())
        {
            // Assert
            Assert.That(testStep.Executed, Is.True);
            Assert.That(testStep.Reverted, Is.False);

            Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        }
        
        Assert.That(result.Steps, Has.Count.EqualTo(1));
        Assert.That(result.Steps.Single(), Is.TypeOf<TestStepDiff>());
    }
    
    [Test]
    public void Insert_AddsInsertStep()
    {
        // Act
        var nodeId = new NodeId("Test", 1);
        var node = new ParagraphNode(nodeId, null, null);
        
        // Act
        transaction.Insert(node, builder.Root);
        
        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        var step = transaction.Steps.Single();
        Assert.That(step, Is.TypeOf<InsertStep>());
        
        transaction.Commit();
        Assert.That(builder.Document.FindNodeOrDefault(nodeId), Is.EqualTo(node));
    }
    
    [Test]
    public void DeleteNode_AddsDeleteStep()
    {
        // Act
        var node = builder.TestNode();
        transaction.Delete(node.Id);
        
        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<DeleteStep>());
        
        transaction.Commit();
        Assert.That(builder.Document.FindNodeOrDefault(node.Id), Is.EqualTo(node));
    }
    
    [Test]
    public void DeleteRange_AddsDeleteRangeStep()
    {
        // Act
        DNode node = null!;
        DNode node2 = null!;

        builder.Paragraph(t =>
        {
            node = t.TestNode();
            node2 = t.TestNode();
        });
        
        
        transaction.DeleteRange(node.Id, node2.Id);
        
        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<DeleteRangeStep>());
        
        transaction.Commit();
        Assert.That(builder.Document.FindNodeOrDefault(node.Id), Is.EqualTo(node));
        Assert.That(builder.Document.FindNodeOrDefault(node2.Id), Is.EqualTo(node2));
    }
    
    [Test]
    public void MoveRange_AddsMoveRangeStep()
    {
        // Act
        transaction.MoveRange(new NodeId(), new NodeId(), TestBlockElementNode.Empty(), null);
        
        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<MoveRangeStep>());
    }
    
    [Test]
    public void ReplaceNode_AddsReplaceNodeStep()
    {
        // Act
        transaction.ReplaceNode(TestNode.Empty(), node => node);
        
        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<ReplaceNodeStep>());
    }
    
    [Test]
    public void ReplaceNodeRange_AddsReplaceNodeRangeStep()
    {
        // Act
        transaction.ReplaceNodeRange(new NodeId("Test", 1), new NodeId("Test", 2), node => node);
        
        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<ReplaceNodeRangeStep>());
    }

    [Test]
    public void UpdateMark_AddsUpdateMarkStep()
    {
        // Act
        transaction.UpdateMark(new NodeId("", 1), new NodeId("", 2), MarkKey.Color, "");

        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<UpdateMarkStep>());
    }
    
    [Test]
    public void UpdateAttributes_AddsUpdateAttributeStep()
    {
        // Act
        transaction.UpdateAttributes(new TextNode(new NodeId("", 1), null, null), () => {});

        // Assert
        Assert.That(transaction.Steps, Has.Count.EqualTo(1));
        Assert.That(transaction.Steps.Single(), Is.TypeOf<UpdateAttributeStep>());
    }

    [Test]
    public void CalculateMarks_ReturnsExpectedMarks()
    {
        // Arrange
        userStateService.AddPendingMark(MarkKey.Color, "b");
        userStateService.AddPendingMark(MarkKey.FontStyle, "italic");
        
        // Act
        var actual = transaction.CalculateMarks(new Dictionary<MarkKey, string>
        {
            { MarkKey.Color, "a" },
            { MarkKey.FontWeight, "bold" }
        });

        // Assert
        Assert.That(actual, Is.EquivalentTo(new Dictionary<MarkKey, string>
        {
            { MarkKey.Color, "b" },
            { MarkKey.FontWeight, "bold" },
            { MarkKey.FontStyle, "italic" },
        }));
    }

    private class TestStep : IStep
    {
        public bool Executed;
        public bool Reverted;
        
        public IReadOnlyList<StepDiff> Execute(IRunningTransaction transaction, DScratchDocument document)
        {
            Executed = true;
            return [new TestStepDiff()];
        }

        public IReadOnlyList<StepDiff> Revert(DScratchDocument document)
        {
            Reverted = true;
            return [new TestStepDiff()];
        }
    }
}