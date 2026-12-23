using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Tests.Helpers;
using DScratch.Transactions;
using DScratch.Transactions.Steps;
using NUnit.Framework.Constraints;

namespace DScratch.Tests.DScratchTests.Transactions.Steps;

public class UpdateMarkStepTest
{
    private TreeBuilder builder;
    private TestTransactionFake transactionFake;

    [SetUp]
    public void SetUp()
    {
        builder = new TreeBuilder();
        transactionFake = new TestTransactionFake();
    }

    [Test]
    public void AddsGivenMark_ToGivenNode()
    {
        // Arrange
        var node = builder.Text("a");
        
        // Act
        var step = new UpdateMarkStep(node.Id, null, MarkKey.FontWeight, "bold");
        var result = step.Execute(transactionFake, builder.Document);
        
        // Assert
        Assert.That(node.Marks, Has.Count.EqualTo(1));
        Assert.That(node.Marks.Single().Key, Is.EqualTo(MarkKey.FontWeight));
        Assert.That(node.Marks.Single().Value, Is.EqualTo("bold"));
        Assert.That(transactionFake.ChangedNodes, Is.EquivalentTo([node]));
        AssertHelper.ThatStepsEqualTo(result, Is.TypeOf<StepDiff.UpdateMarksDiff>());
    }

    [Test]
    public void AddsGivenMark_ToRangeOfNodes()
    {
        // Arrange
        TextNode text1 = null!;
        TextNode text2 = null!;
        TextNode text3 = null!;
        TextNode text4 = null!;
        TextNode text5 = null!;
        var parent = builder.TestInlineElementNode(t =>
        {
            text1 = t.Text("a");
            text2 = t.Text("b");
            text3 = t.Text("c");
            text4 = t.Text("d");
            text5 = t.Text("e");
        });
        
        // Act
        var step = new UpdateMarkStep(text2.Id, text5.Id, MarkKey.FontWeight, "bold");
        var result = step.Execute(transactionFake, builder.Document);

        // Assert
        Assert.That(parent.ChildNodes, Is.EquivalentTo([text1, text2, text3, text4, text5]));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text1.Marks, Is.Empty);
            AssertIsBold(text2);
            AssertIsBold(text3);
            AssertIsBold(text4);
            Assert.That(text5.Marks, Is.Empty);
        }
        
        AssertSteps(result, 3);
    }
    
    [Test]
    public void AddsGivenMark_ToRangeOfNodes_WithNoEnd()
    {
        // Arrange
        TextNode text1 = null!;
        TextNode text2 = null!;
        TextNode text3 = null!;
        TextNode text4 = null!;
        TextNode text5 = null!;
        var parent = builder.TestInlineElementNode(t =>
        {
            text1 = t.Text("a");
            text2 = t.Text("b");
            text3 = t.Text("c");
            text4 = t.Text("d");
            text5 = t.Text("e");
        });
        
        // Act
        var step = new UpdateMarkStep(text3.Id, null, MarkKey.FontWeight, "bold");
        var result = step.Execute(transactionFake, builder.Document);

        // Assert
        Assert.That(parent.ChildNodes, Is.EquivalentTo([text1, text2, text3, text4, text5]));
        using (Assert.EnterMultipleScope())
        {
            Assert.That(text1.Marks, Is.Empty);
            Assert.That(text2.Marks, Is.Empty);
            AssertIsBold(text3);
            AssertIsBold(text4);
            AssertIsBold(text5);
        }
        
        AssertSteps(result, 3);
    }
    
    [Test]
    public void AddsGivenMark_ToRangeOfNodes_WithNoStart()
    {
        // Arrange
        TextNode text1 = null!;
        TextNode text2 = null!;
        TextNode text3 = null!;
        TextNode text4 = null!;
        TextNode text5 = null!;
        var parent = builder.TestInlineElementNode(t =>
        {
            text1 = t.Text("a");
            text2 = t.Text("b");
            text3 = t.Text("c");
            text4 = t.Text("d");
            text5 = t.Text("e");
        });
        
        // Act
        var step = new UpdateMarkStep(null, text4.Id, MarkKey.FontWeight, "bold");
        var result = step.Execute(transactionFake, builder.Document);

        // Assert
        Assert.That(parent.ChildNodes, Is.EquivalentTo([text1, text2, text3, text4, text5]));
        using (Assert.EnterMultipleScope())
        {
            AssertIsBold(text1);
            AssertIsBold(text2);
            AssertIsBold(text3);
            Assert.That(text4.Marks, Is.Empty);
            Assert.That(text5.Marks, Is.Empty);
        }
        
        AssertSteps(result, 3);
    }
    
    [Test]
    public void AddsGivenMark_ToRangeOfNodes_AndSplitsNodes()
    {
        // Arrange
        TextNode text1 = null!;
        TextNode text2 = null!;
        TextNode text3 = null!;
        var parent = builder.TestInlineElementNode(t =>
        {
            text1 = t.Text("ab");
            text2 = t.Text("cd");
            text3 = t.Text("ef");
        });
        
        // Act
        var step = new UpdateMarkStep(text1.LastId, text3.LastId, MarkKey.FontWeight, "bold");
        var result = step.Execute(transactionFake, builder.Document);

        // Assert
        Assert.That(parent.ChildNodes, Has.Count.EqualTo(5));
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(((TextNode)parent.ChildNodes[0]).TextContent, Is.EqualTo("a"));
            Assert.That(((TextNode)parent.ChildNodes[1]).TextContent, Is.EqualTo("b"));
            Assert.That(((TextNode)parent.ChildNodes[2]).TextContent, Is.EqualTo("cd"));
            Assert.That(((TextNode)parent.ChildNodes[3]).TextContent, Is.EqualTo("e"));
            Assert.That(((TextNode)parent.ChildNodes[4]).TextContent, Is.EqualTo("f"));
        }
        
        using (Assert.EnterMultipleScope())
        {
            Assert.That(parent.ChildNodes[0].Marks, Is.Empty);
            AssertIsBold(parent.ChildNodes[1]);
            AssertIsBold(parent.ChildNodes[2]);
            AssertIsBold(parent.ChildNodes[3]);
            Assert.That(parent.ChildNodes[4].Marks, Is.Empty);
        }
        
        AssertSteps(result, 3, [
            ..AssertStepDiffHelper.SplitTextTypes,
            ..AssertStepDiffHelper.SplitTextTypes
        ]);
    }

    private static void AssertIsBold(DNode node)
    {
        Assert.That(node.Marks, Is.EquivalentTo(new Dictionary<MarkKey, string>
        {
            { MarkKey.FontWeight, "bold" }
        }));
    }
    
    private static void AssertSteps(IReadOnlyList<StepDiff?> result, int elementsUpdatedCount, IEnumerable<IResolveConstraint>? additionalAsserts = null)
    {
        var steps = AssertStepDiffHelper.Repeat<StepDiff.UpdateMarksDiff>(elementsUpdatedCount);
        if (additionalAsserts is not null) steps = [..additionalAsserts, ..steps];
        AssertHelper.ThatStepsEqualTo(result, expected: [.. steps]);
    }
}