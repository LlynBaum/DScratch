using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;
using DScratch.Transactions.Steps.Helpers;

namespace DScratch.Transactions.Steps;

internal class DeleteRangeStep(NodeId? start, NodeId? end) : NodeRangeStepBase(start, end)
{
    protected override void Execute(DNode? startNode, DNode? endNode, IRunningTransaction transaction, List<StepDiff?> steps)
    {
        var current = startNode;
        while (current is not null && current.Id != endNode?.Id)
        {
            if (current.IsDeleted)
            {
                current = current.NextSibling();
                continue;
            }
            
            current.Delete();
            steps.Add(current.ToDeleteSteps());
            transaction.NotifyNodeChange(current);
            current = current.NextSibling();
        }
    }

    public override IReadOnlyList<StepDiff> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}