using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;
using DScratch.Transactions.Steps.Helpers;

namespace DScratch.Transactions.Steps;

internal class UpdateMarkStep(NodeId? start, NodeId? end, MarkKey key, string value) : IStep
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
        
        UpdateNodes(startNode, endNode, transaction, steps);
        return steps;
          
        DNode? GetNodeOrDefault(NodeId? nodeId)
        {
            return nodeId.HasValue
                ? document.FindNode(nodeId.Value)
                : null;
        }
    }
    
    private void UpdateNodes(
        DNode? startNode,
        DNode? endNode,
        IRunningTransaction transaction,
        List<StepDiff?> steps)
    {
        var current = startNode;
        while (current is not null && current.Id != endNode?.Id)
        {
            var next = current.NextSibling();
            
            if (!current.IsDeleted)
            {
                current.SetMark(key, value);
                transaction.NotifyNodeChange(current);
                steps.Add(current.ToMarkUpdate());
            }

            current = next;
        }
    }
    
    private static (DNode Node, IReadOnlyList<StepDiff?> StepDiffs) GetRightSplitPart(IRunningTransaction transaction, DScratchDocument document, TextLeaf textNode, NodeId nodeId)
    {
        if (textNode.Length == 1)
        {
            return (textNode, []);
        }
        
        var offset = (int)(nodeId.Clock - textNode.Id.Clock);
        var splitNode = textNode.Split(offset);

        if (splitNode is null)
        {
            throw new InvalidOperationException($"NodeId {nodeId} was outside of TextNode range.");
        }

        var steps = SplitTextHelper.GenerateSplitSteps(transaction, document, textNode, splitNode, offset);
        return (splitNode, steps);
    }

    public IReadOnlyList<StepDiff?> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}