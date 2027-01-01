using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;
using DScratch.Transactions.Steps.Helpers;

namespace DScratch.Transactions.Steps;

internal class DeleteStep(NodeId nodeId) : IStep
{
    public IReadOnlyList<StepDiff?> Execute(IRunningTransaction transaction, DScratchDocument document)
    {
        var node = document.FindNodeOrDefault(nodeId) ?? throw new ArgumentException($"Could not find node {nodeId}");

        var stepDiffs = new List<StepDiff?>();
        if (node is TextLeaf textLeaf)
        {
            var result = SplitTextNode(transaction, document, textLeaf, nodeId);
            node = result.Node;
            stepDiffs.AddRange(result.StepDiffs);
        }
        
        node.Delete();
        transaction.NotifyNodeChange(node);
        stepDiffs.Add(node.ToDeleteSteps());
        return stepDiffs;
    }

    private static (DNode Node, IReadOnlyList<StepDiff?> StepDiffs) SplitTextNode(IRunningTransaction transaction, DScratchDocument document, TextLeaf textLeaf, NodeId nodeId)
    {
        if (textLeaf.Length == 1)
        {
            return (textLeaf, []);
        }
        
        var offset = GraphemeHelper.CalculateOffsetBeforeGrapheme(textLeaf, nodeId.Clock - textLeaf.Id.Clock);
        var splitNode = textLeaf.Split(offset);

        if (splitNode is null)
        {
            throw new InvalidOperationException($"NodeId {nodeId} was outside of TextNode range.");
        }

        var steps1 = splitNode.Id != textLeaf.Id 
            ? SplitTextHelper.GenerateSplitSteps(transaction, document, textLeaf, splitNode, offset) 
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