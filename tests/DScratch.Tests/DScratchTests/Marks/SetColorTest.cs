using DScratch.Marks;
using DScratch.Tests.Helpers;
using DScratch.Tests.Helpers.TestNodes;

namespace DScratch.Tests.DScratchTests.Marks;

public class SetColorTest
{
    [Test]
    public void Execute_AddsColorMarkToAllNodes()
    {
        // Arrange
        var transactionSpy = new DTransactionSpy();
        
        var node1 = TestNode.Empty(new NodeId("Test", 1));
        var node2 = TestNode.Empty(new NodeId("Test", 2));
        
        // Act
        new SetColor("#fff").Execute(transactionSpy, node1, node1.Id, node2.LastId);
        
        // Assert
        Assert.That(transactionSpy.UpdateMarkCalls, Is.EquivalentTo([
            (node1.Id, node2.LastId, MarkKey.Color, "#fff")
        ]));
    }
    
    [Test]
    public void Execute_OverwritesColorMarkToAllNodes()
    {
        // Arrange
        var transactionSpy = new DTransactionSpy();
        
        var node1 = TestNode.Empty(new NodeId("Test", 1));
        var node2 = TestNode.Empty(new NodeId("Test", 2));
        node1.SetMark(MarkKey.Color, "#000");
        node2.SetMark(MarkKey.Color, "#002");
        
        // Act
        new SetColor("#fff").Execute(transactionSpy, node1, node1.Id, node2.LastId);
        
        // Assert
        Assert.That(transactionSpy.UpdateMarkCalls, Is.EquivalentTo([
            (node1.Id, node2.LastId, MarkKey.Color, "#fff")
        ]));
    }
    
    [Test]
    public void AddPending_AddsMarkToPendingMarks()
    {
        // Arrange
        var service = new UserStateServiceFake();
        
        // Act
        new SetColor("#fff").AddPending(service);
        
        // Assert
        Assert.That(service.AddedMarks, Has.Count.EqualTo(1));
        Assert.That(service.AddedMarks.ContainsKey(MarkKey.Color), Is.True);
        Assert.That(service.AddedMarks[MarkKey.Color], Is.EqualTo("#fff"));
    }
}