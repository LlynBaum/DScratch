using DScratch.Interactions;
using DScratch.Interactions.UserStates;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Rendering;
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
    private Func<SelectionInfo?>? getCursorPosition;

    public IReadOnlyList<IStep> Steps => steps;

    public DScratchDocument Document => document;
    
    public DNode Root => document.Root;

    public INodeFactory NodeFactory => nodeFactory;

    public TransactionResult Commit()
    {
        var stepDiffs = steps.SelectMany(s => s.Execute(this, document)).ToList();
        
        var cleanUpSteps = CleanupTree(modifiedNodes);
        stepDiffs = [..stepDiffs, ..cleanUpSteps];
        
        modifiedNodes.Clear();
        
        return new TransactionResult(stepDiffs, getCursorPosition?.Invoke());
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

    public void AddCursorPosition(DNode node, int offset)
    {
        getCursorPosition = () => new SelectionInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = node.Id.Value,
            AnchorOffset = offset,
            FocusId = node.Id.Value,
            FocusOffset = offset
        };
    }
    
    public void AddCursorPosition(SelectionInfo selectionInfo)
    {
        getCursorPosition = () => selectionInfo;
    }

    public void AddCursorPosition(Func<SelectionInfo> selectionInfo)
    {
        getCursorPosition = selectionInfo;
    }

    public TextNode? SplitText(TextNode node, int offset)
    {
        var splitNode = node.Split(offset);
        
        if (splitNode is not null && splitNode.Id != node.Id)
        {
            steps.Add(new SplitTextStep(node, splitNode, offset));
        }
        
        return splitNode;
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

                var currentPosition = CleanUpHelper.AdjustSelection(getCursorPosition?.Invoke(), node, origin);
                getCursorPosition = () => currentPosition;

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

                var currentPosition = CleanUpHelper.AdjustSelection(getCursorPosition?.Invoke(), rightOrigin, node);
                getCursorPosition = () => currentPosition;
                
                node.AddText(rightOrigin.TextContent);
                rightOrigin.Parent!.RemoveChild(rightOrigin);
                document.RemoveNode(rightOrigin);
            }
        }

        return result;
    }
}