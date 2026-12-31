using DScratch.Interactions;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Tests.Helpers;

public class DTransactionSpy : ITransaction, IRunningTransaction
{
    public DScratchDocument Document { get; set; } = null!;
    public DNode Root { get; set; } = null!;
    public INodeFactory NodeFactory { get; set; } = null!;

    public List<(DNode Node, BlockNode Parent)> InsertCalls { get; } = [];
    public List<NodeId> DeleteCalls { get; } = [];
    public List<(NodeId? Start, NodeId? End)> DeleteRangeCalls { get; } = [];
    public List<(NodeId? Start, NodeId? End, BlockNode TargetParent, NodeId? TargetOrigin)> MoveRangeCalls { get; } = [];
    public List<(DNode Node, Func<DNode, DNode> CopyFactory)> ReplaceNodeCalls { get; } = [];
    public List<(NodeId? start, NodeId? end, Func<DNode, DNode> CopyFactory)> ReplaceNodeRangeCalls { get; } = [];
    public List<(NodeId? start, NodeId? end, MarkKey Key, string Value)> UpdateMarkCalls { get; } = [];
    public List<(DNode Node, Action update)> UpdateAttributesCalls { get; } = [];
    public List<(CursorTarget?, CursorTarget?, SelectionDirection?, CursorInfo? cursorInfo)> AddCursorPositionSelectionCalls { get; } = [];
    public List<IReadOnlyDictionary<MarkKey, string>> CalculateMarksCalls { get; } = [];
    public List<DNode> NotifyNodeChangeCalls { get; } = [];
    public int CommitCallCount { get; private set; }

    public Func<TransactionResult>? OnCommit { get; set; }
    public Func<IReadOnlyDictionary<MarkKey, string>, IReadOnlyDictionary<MarkKey, string>>? OnCalculateMarks { get; set; }

    public DTransactionSpy(
        DScratchDocument? document = null,
        DNode? root = null,
        INodeFactory? nodeFactory = null)
    {
        if (document is not null) Document = document;
        if (root is not null) Root = root;
        if (nodeFactory is not null) NodeFactory = nodeFactory;
    }

    TransactionResult ITransaction.Commit()
    {
        CommitCallCount++;
        return OnCommit?.Invoke() ?? new TransactionResult([]);
    }

    public void Insert(DNode node, BlockNode parent)
    {
        InsertCalls.Add((node, parent));
    }

    public void Delete(NodeId nodeId)
    {
        DeleteCalls.Add(nodeId);
    }

    public void DeleteRange(NodeId? start, NodeId? end)
    {
        DeleteRangeCalls.Add((start, end));
    }

    public void MoveRange(NodeId? start, NodeId? end, BlockNode targetParent, NodeId? targetOrigin)
    {
        MoveRangeCalls.Add((start, end, targetParent, targetOrigin));
    }

    public void ReplaceNode(DNode node, Func<DNode, DNode> copyFactory)
    {
        ReplaceNodeCalls.Add((node, copyFactory));
    }

    public void ReplaceNodeRange(NodeId? start, NodeId? end, Func<DNode, DNode> copyFactory)
    {
        ReplaceNodeRangeCalls.Add((start, end, copyFactory));
    }

    public void UpdateMark(NodeId? start, NodeId? end, MarkKey key, string value)
    {
        UpdateMarkCalls.Add((start, end, key, value));
    }

    public void UpdateAttributes(DNode node, Action update)
    {
        UpdateAttributesCalls.Add((node, update));
    }

    public void AddCursorPosition(CursorTarget anchor)
    {
        AddCursorPositionSelectionCalls.Add((anchor, null, null, null));
    }

    public void AddCursorPosition(CursorTarget anchor, CursorTarget focus, SelectionDirection direction)
    {
        AddCursorPositionSelectionCalls.Add((anchor, focus, direction, null));
    }

    public void AddCursorPosition(CursorInfo cursorInfo)
    {
        AddCursorPositionSelectionCalls.Add((null, null, null, cursorInfo));
    }

    public IReadOnlyDictionary<MarkKey, string> CalculateMarks(IReadOnlyDictionary<MarkKey, string> activeMarks)
    {
        CalculateMarksCalls.Add(activeMarks);
        return OnCalculateMarks?.Invoke(activeMarks) ?? activeMarks;
    }

    public void NotifyNodeChange(DNode node)
    {
        NotifyNodeChangeCalls.Add(node);
    }
}
