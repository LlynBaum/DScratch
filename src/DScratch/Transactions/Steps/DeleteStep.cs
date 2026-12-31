using DScratch.Nodes;
using DScratch.Rendering;

namespace DScratch.Transactions.Steps;

internal class DeleteStep(NodeId nodeId) : IStep
{
    public IReadOnlyList<StepDiff?> Execute(IRunningTransaction transaction, DScratchDocument document)
    {
        var node = document.FindNodeOrDefault(nodeId) ?? throw new ArgumentException($"Could not find node {nodeId}");

        var stepDiffs = new List<StepDiff?>();
        if (node is TextBaseNode textNode)
        {
            var result = SplitTextNode(transaction, document, textNode, nodeId);
            node = result.Node;
            stepDiffs.AddRange(result.StepDiffs);
        }
        
        node.Delete();
        transaction.NotifyNodeChange(node);
        stepDiffs.Add(node.ToDeleteSteps());
        return stepDiffs;
    }

    private static (DNode Node, IReadOnlyList<StepDiff?> StepDiffs) SplitTextNode(IRunningTransaction transaction, DScratchDocument document, TextBaseNode textNode, NodeId nodeId)
    {
        if (textNode.Length == 1)
        {
            return (textNode, []);
        }
        
        var offset = GraphemeHelper.CalculateOffsetBeforeGrapheme(textNode, nodeId.Clock - textNode.Id.Clock);
        var splitNode = textNode.Split(offset);

        if (splitNode is null)
        {
            throw new InvalidOperationException($"NodeId {nodeId} was outside of TextNode range.");
        }

        var steps1 = splitNode.Id != textNode.Id 
            ? SplitTextHelper.GenerateSplitSteps(transaction, document, textNode, splitNode, offset) 
            : [];
        
        if (splitNode.Length == 1)
        {
            return (splitNode, steps1);
        }

        var graphemeSize = GraphemeHelper.GetNextTextElementLength(splitNode);
        var splitNode2 = splitNode.Split(graphemeSize);
        var steps2 = splitNode2 is not null 
            ? SplitTextHelper.GenerateSplitSteps(transaction, document, splitNode, splitNode2, graphemeSize) 
            : [];

        return (splitNode, [.. steps1, .. steps2]);
    }

    public IReadOnlyList<StepDiff> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}