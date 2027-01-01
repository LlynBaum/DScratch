using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;

namespace DScratch.Transactions.Steps;

public class ReplaceNodeRangeStep(NodeId? start, NodeId? end, Func<DNode, DNode> copyFactory) : IStep
{
    public IReadOnlyList<StepDiff?> Execute(IRunningTransaction transaction, DScratchDocument document)
    {
        if (start is null && end is null) return [];
        
        var steps = new List<StepDiff?>();
        
        var startNode = GetNodeOrDefault(start);
        if (startNode is TextLeaf startTextLeaf)
        {
            (startNode, var stepDiffs) = GetRightSplitPart(transaction, document, startTextLeaf, start!.Value);
            steps.AddRange(stepDiffs);
        }
        
        var endNode = GetNodeOrDefault(end);
        if (endNode is TextLeaf endTextLeaf)
        {
            (endNode, var stepDiffs) = GetRightSplitPart(transaction, document, endTextLeaf, end!.Value);
            steps.AddRange(stepDiffs);
        }
        
        // if the start or end is the parent of the other node, we know that we can just delete from that node until the end of that parent.
        if (startNode?.Parent == endNode) endNode = null;
        if (endNode?.Parent == startNode) startNode = null;
        
        startNode ??= endNode?.Parent.FirstChild;
        
        if (startNode is null)
        {
            throw new ArgumentException($"Could not infer a start node for move step: Start: '{start}' - End: '{end}'");
        }
        
        if (endNode is not null && startNode.Parent.Id != endNode.Parent.Id)
        {
            throw new ArgumentException("Start and End node must be of the same parent.");
        }
        
        ReplaceNodes(startNode, endNode, transaction, steps);
        return steps;
        
        DNode? GetNodeOrDefault(NodeId? nodeId)
        {
            return nodeId.HasValue
                ? document.FindNode(nodeId.Value)
                : null;
        }
    }
    
    private void ReplaceNodes(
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
    
    private static (DNode Node, IReadOnlyList<StepDiff?> StepDiffs) GetRightSplitPart(IRunningTransaction transaction, DScratchDocument document, TextLeaf textLeaf, NodeId nodeId)
    {
        if (textLeaf.Length == 1)
        {
            return (textLeaf, []);
        }
        
        var offset = (int)(nodeId.Clock - textLeaf.Id.Clock);
        var splitNode = textLeaf.Split(offset);

        if (splitNode is null)
        {
            throw new InvalidOperationException($"NodeId {nodeId} was outside of TextNode range.");
        }

        var steps = SplitTextHelper.GenerateSplitSteps(transaction, document, textLeaf, splitNode, offset);
        return (splitNode, steps);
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

    public IReadOnlyList<StepDiff?> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}