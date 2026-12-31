using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;

namespace DScratch.Transactions.Steps;

internal static class SplitTextHelper
{
    internal static IReadOnlyList<StepDiff?> GenerateSplitSteps(
        IRunningTransaction transaction,
        DScratchDocument document,
        TextLeaf node,
        TextLeaf splitNode,
        int offset)
    {
        if (splitNode.IsDeleted)
        {
            return [];
        }
        
        document.AddNode(splitNode);
        transaction.NotifyNodeChange(node);
        transaction.NotifyNodeChange(splitNode);
        
        return
        [
            new StepDiff.DeleteTextDiff(node.Id.Value, offset, splitNode.Length),
            ..splitNode.ToInsertSteps()
        ];
    }
}