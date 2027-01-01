using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;
using DScratch.Transactions.Steps.Helpers;

namespace DScratch.Transactions.Steps;

public class ReplaceNodeRangeStep(NodeId? start, NodeId? end, Func<DNode, DNode> copyFactory) : NodeRangeStepBase(start, end)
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
            
            var newNode = copyFactory(current);
            if (newNode is BlockNode blockNode)
            {
                blockNode.ClaimChildNodes();
            }

            current.Parent.ReplaceChild(current, newNode);
        
            transaction.Document.RemoveNode(current);
            transaction.Document.AddNode(newNode);
            transaction.NotifyNodeChange(newNode);
            
            steps.Add(current.ToDeleteSteps());
            steps.AddRange(newNode.ToInsertSteps());
            
            current = current.NextSibling();
        }
    }

    public override IReadOnlyList<StepDiff?> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}