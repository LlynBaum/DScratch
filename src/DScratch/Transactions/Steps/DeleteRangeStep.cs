using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;

namespace DScratch.Transactions.Steps;

internal class DeleteRangeStep(NodeId? start, NodeId? end) : IStep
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

        var nearestBlockStart = startNode as BlockNode ?? startNode?.Parent;
        var nearestBlockEnd = endNode as BlockNode ?? endNode?.Parent;

        if (nearestBlockStart is not null && nearestBlockEnd is not null && nearestBlockStart != nearestBlockEnd)
        {
            throw new InvalidOperationException("Start and End must be within the same block element.");
        }

        DNode firstNodeToDelete;
        if (startNode is TextLeaf startTextLeaf)
        {
            var (node, stepDiffs) = SplitTextNode(transaction, document, startTextLeaf, start!.Value);
            steps.AddRange(stepDiffs);
            firstNodeToDelete = node;

            if (endNode is not null && endNode.Id == startTextLeaf.Id)
            {
                endNode = node;
            }
        }
        else
        {
            firstNodeToDelete = startNode ?? nearestBlockEnd!.FirstChild!;
        }

        DNode? lastNodeToDelete;
        if (endNode is TextLeaf endTextLeaf)
        {
            var (node, stepDiffs) = SplitTextNode(transaction, document, endTextLeaf, end!.Value);
            steps.AddRange(stepDiffs);
            lastNodeToDelete = node;
        }
        else
        {
            lastNodeToDelete = endNode;
        }

        DeleteNodes(firstNodeToDelete, lastNodeToDelete, transaction, steps);
        return steps;
    }
    
    private static void DeleteNodes(
        DNode? startNode,
        DNode? endNode,
        IRunningTransaction transaction,
        List<StepDiff?> steps)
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

        if (current is { IsDeleted: false })
        {
            current.Delete();
            steps.Add(current.ToDeleteSteps());
            transaction.NotifyNodeChange(current);
        }
    }

    private static DNode GetEndParent(DNode lastNodeToDelete, DNode nearestBlock)
    {
        if (lastNodeToDelete == nearestBlock) return lastNodeToDelete;
        
        var current = lastNodeToDelete;
        while (current.Parent != nearestBlock)
        {
            current = current.Parent;
        }

        return current;
    }
    
    private static (DNode Node, IReadOnlyList<StepDiff?> StepDiffs) SplitTextNode(IRunningTransaction transaction, DScratchDocument document, TextLeaf textLeaf, NodeId nodeId)
    {
        if (textLeaf.Length == 1)
        {
            return (textLeaf, []);
        }
        
        var offset = (int)(nodeId.Clock - textLeaf.Id.Clock);
        if (offset == 0)
        {
            return (textLeaf, []);
        }
        
        var splitNode = textLeaf.Split(offset);

        if (splitNode is null)
        {
            throw new InvalidOperationException($"NodeId {nodeId} was outside of TextNode range.");
        }

        var steps = SplitTextHelper.GenerateSplitSteps(transaction, document, textLeaf, splitNode, offset);
        return (splitNode, steps);
    }
    
    public IReadOnlyList<StepDiff> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}