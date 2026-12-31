using DScratch.Nodes;

namespace DScratch.Transactions.Steps;

public class ReplaceNodeRangeStep(NodeId? start, NodeId? end, Func<DNode, DNode> copyFactory) : IStep
{
    public IReadOnlyList<StepDiff?> Execute(IRunningTransaction transaction, DScratchDocument document)
    {
        if (start is null && end is null) return [];
        
        var steps = new List<StepDiff?>();
        
        var startNode = start.HasValue ? document.FindNode(start.Value) : null;
        var endNode = end.HasValue ? document.FindNode(end.Value) : null;
        
        // if the start or end is the parent of the other node, we know that we can just delete from that node until the end of that parent.
        if (startNode?.Parent == endNode) endNode = null;
        if (endNode?.Parent == startNode) startNode = null;
        
        throw new NotImplementedException();
    }

    public IReadOnlyList<StepDiff?> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}