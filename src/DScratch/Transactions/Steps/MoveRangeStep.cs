using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;
using DScratch.Transactions.Steps.Helpers;

namespace DScratch.Transactions.Steps;

internal class MoveRangeStep(NodeId? start, NodeId? end, BlockNode targetParent, NodeId? targetOriginId) : NodeRangeStepBase(start, end)
{
    protected override void Execute(DNode? startNode, DNode? endNode, IRunningTransaction transaction, List<StepDiff?> steps)
    {
        var existingFirstChild = targetOriginId is null ? targetParent.FirstChild : null;
        var targetOrigin = GetNodeOrDefault(targetOriginId);
        if (targetOrigin is TextLeaf targetOriginTextLeaf)
        {
            (targetOrigin, var stepDiffs) = GetLeftSplitPart(transaction, transaction.Document, targetOriginTextLeaf, targetOriginId!.Value);
            steps.AddRange(stepDiffs);
        } 
        
        MoveNodes(
            startNode: startNode,
            endNode: endNode,
            targetOrigin: targetOrigin,
            transaction: transaction,
            steps: steps,
            existingFirstChild: existingFirstChild);
        
        return;
        
        DNode? GetNodeOrDefault(NodeId? nodeId)
        {
            return nodeId.HasValue
                ? transaction.Document.FindNode(nodeId.Value)
                : null;
        }
    }

    private void MoveNodes(
        DNode? startNode,
        DNode? endNode,
        DNode? targetOrigin,
        IRunningTransaction transaction,
        List<StepDiff?> steps,
        DNode? existingFirstChild)
    {
        var current = startNode;
        while (current is not null && current.Id != endNode?.Id)
        {
            var next = current.NextSibling();
            
            if (current.Id == targetParent.Id)
            {
                current = next;
                continue;
            }
            
            if (!current.IsDeleted)
            {
                MoveNode(
                    current: current, 
                    origin: targetOrigin, 
                    rightOrigin: targetOrigin?.NextSibling() ?? existingFirstChild,
                    transaction: transaction, 
                    steps: steps);
                
                targetOrigin = current;
            }

            current = next;
        }
    }

    private void MoveNode(
        DNode current, 
        DNode? origin,
        DNode? rightOrigin,
        IRunningTransaction transaction,
        List<StepDiff?> steps)
    {
        current.Relink(origin?.LastId, rightOrigin?.Id);
        targetParent.InsertChild(current);
        transaction.NotifyNodeChange(current);
        steps.AddRange(current.ToMoveStep());
    }

    private static (DNode Node, IReadOnlyList<StepDiff?> StepDiffs) GetLeftSplitPart(IRunningTransaction transaction, DScratchDocument document, TextLeaf textLeaf, NodeId nodeId)
    {
        if (textLeaf.Length == 1 || textLeaf.LastId == nodeId)
        {
            return (textLeaf, []);
        }
        
        var offset = (int)(nodeId.Clock - textLeaf.Id.Clock + 1);
        var splitNode = textLeaf.Split(offset);

        if (splitNode is null)
        {
            throw new InvalidOperationException($"NodeId {nodeId} was outside of TextNode range.");
        }

        var steps = SplitTextHelper.GenerateSplitSteps(transaction, document, textLeaf, splitNode, offset);
        return (textLeaf, steps);
    }

    public override IReadOnlyList<StepDiff> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}