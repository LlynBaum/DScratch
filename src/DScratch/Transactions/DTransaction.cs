using DScratch.Interactions;
using DScratch.Interactions.UserStates;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Rendering;
using DScratch.Transactions.Cursor;
using DScratch.Transactions.Steps;

namespace DScratch.Transactions;

internal class DTransaction(
    DScratchDocument document,
    INodeFactory nodeFactory,
    IUserStateService userStateService,
    bool disableCleanUp) 
    : ITransaction, IRunningTransaction
{
    private readonly List<IStep> steps = [];
    private readonly HashSet<DNode> modifiedNodes = [];
    private CursorTarget? anchorCursorTarget;
    private CursorTarget? focusCursorTarget;
    private SelectionDirection? selectionDirection;

    public IReadOnlyList<IStep> Steps => steps;

    public DScratchDocument Document => document;
    
    public DNode Root => Document.Root;

    public INodeFactory NodeFactory => nodeFactory;

    public TransactionResult Commit()
    {
        try
        {
            var stepDiffs = steps.SelectMany(s => s.Execute(this, Document)).ToList();
            
            var cleanUpSteps = CleanupTree(modifiedNodes);
            stepDiffs = [..stepDiffs, ..cleanUpSteps];
        
            modifiedNodes.Clear();

            var cursorInfo = CursorResolver.ResolveCursorInfo(anchorCursorTarget, focusCursorTarget, selectionDirection, Document);
            return new TransactionResult(stepDiffs, cursorInfo);
        }
        catch (Exception e)
        {
            // TODO: rollback? would be cool to prevent messing up the Tree.
            throw new TransactionException(e, steps);
        }
    }
    
    public void Insert(DNode node, DNode parent)
    {
        steps.Add(new InsertStep(node, parent));
    }
    
    public void Delete(NodeId nodeId)
    {
        steps.Add(new DeleteStep(nodeId));
    }
    
    public void DeleteRange(NodeId? start, NodeId? end)
    {
        steps.Add(new DeleteRangeStep(start, end));
    }
    
    public void MoveRange(NodeId? start, NodeId? end, DNode targetParent, NodeId? targetOrigin)
    {
        steps.Add(new MoveRangeStep(start, end, targetParent, targetOrigin));
    }
    
    public void ReplaceNode(DNode node, Func<DNode, DNode> copyFactory)
    {
        steps.Add(new ReplaceNodeStep(node, copyFactory));
    }

    public void UpdateMark(NodeId? start, NodeId? end, MarkKey key, string value)
    { 
        steps.Add(new UpdateMarkStep(start, end, key, value));
    }

    public void UpdateAttributes(DNode node, Action update)
    {
        steps.Add(new UpdateAttributeStep(node, update));
    }

    public void AddCursorPosition(CursorTarget anchor)
    {
        anchorCursorTarget = anchor;
        focusCursorTarget = null;
        selectionDirection = null;
    }
    
    public void AddCursorPosition(CursorTarget anchor, CursorTarget focus, SelectionDirection direction)
    {
        anchorCursorTarget = anchor;
        focusCursorTarget = focus;
        selectionDirection = direction;
    }

    public void AddCursorPosition(CursorInfo cursorInfo)
    {
        var anchor = Document.FindNode(cursorInfo.AnchorNodeId);

        if (cursorInfo.Direction is SelectionDirection.None)
        {
            AddCursorPosition(ToTarget(anchor, cursorInfo.AnchorOffset, true));
            return;
        }
        
        var focus = Document.FindNode(cursorInfo.FocusNodeId);

        // Prefer After on the left end and Before on the right end so deletion shrinks the selection
        var isForward = cursorInfo.Direction is SelectionDirection.Forward;
        AddCursorPosition(
            anchor: ToTarget(anchor, cursorInfo.AnchorOffset, isForward),
            focus: ToTarget(focus, cursorInfo.FocusOffset, !isForward),
            direction: cursorInfo.Direction);
        return;

        static CursorTarget ToTarget(DNode node, int offset, bool preferAfter)
        {
            if (node is not TextNode textNode)
            {
                return CursorTarget.StartOf(node.Id);
            }

            if (preferAfter)
            {
                // -1 -> CursorEdge.Start does NodeId.Clock + 1, we revert this here with -1, because we only want to have the Edge.Start for the case when node is deleted but not actually change the NodeId itself
                return offset > 0
                    ? CursorTarget.After(new NodeId(node.Id.Client, node.Id.Clock + offset - 1))
                    : CursorTarget.Before(textNode.Id);
            }
            
            return offset < textNode.Length
                ? CursorTarget.Before(new NodeId(textNode.Id.Client, textNode.Id.Clock + offset))
                : CursorTarget.After(textNode.LastId);
        }
    }

    public IReadOnlyDictionary<MarkKey, string> CalculateMarks(IReadOnlyDictionary<MarkKey, string> activeMarks)
    {
        var pending = userStateService.PopPending();
        return activeMarks
            .Where(m => !pending.ContainsKey(m.Key))
            .Concat(pending)
            .ToDictionary();
    }

    public void NotifyNodeChange(DNode node) => modifiedNodes.Add(node);

    private List<StepDiff?> CleanupTree(IReadOnlySet<DNode> nodes)
    {
        List<StepDiff?> result = [];
        if(disableCleanUp)
        {
            return result;
        }
        
        foreach (var node in nodes.OfType<TextNode>())
        {
            if (CleanUpHelper.CanMergeWithPrevious(node, out var origin))
            {
                if (!origin.IsDeleted)
                {
                    var textInsert = new StepDiff.InsertTextDiff(
                        origin.Id.Value,
                        origin.Length,
                        node.TextContent);
                
                    result.Add(textInsert);
                    result.Add(node.ToDeleteSteps());
                }

                origin.AddText(node.TextContent);
                node.Parent!.RemoveChild(node);
                document.RemoveNode(node);
            }
            else if (CleanUpHelper.CanMergeWithNext(node, out var rightOrigin))
            {
                if (!rightOrigin.IsDeleted)
                {
                    var textInsert = new StepDiff.InsertTextDiff(
                        node.Id.Value,
                        node.Length,
                        rightOrigin.TextContent);

                    result.Add(textInsert);
                    result.Add(rightOrigin.ToDeleteSteps());
                }
                
                node.AddText(rightOrigin.TextContent);
                rightOrigin.Parent!.RemoveChild(rightOrigin);
                document.RemoveNode(rightOrigin);
            }
        }

        return result;
    }
}