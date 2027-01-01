using DScratch.Interactions;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Tests.Helpers;

internal class TestTransactionFake : ITransaction, IRunningTransaction
{
    public TestTransactionFake()
    {
        NodeFactory = new DNodeFactory(new TestNodeIdGenerator());
    }
    
    public TestTransactionFake(INodeIdGenerator nodeIdGenerator, DScratchDocument? document = null)
    {
        NodeFactory = new DNodeFactory(nodeIdGenerator);
        Document = document!;
    }
    
    public IReadOnlySet<DNode> ChangedNodes => changedNodes;

    private readonly HashSet<DNode> changedNodes = [];

    public DScratchDocument Document { get; } = null!;
    
    public DNode Root { get; } = null!;

    public INodeFactory NodeFactory { get; }

    public TransactionResult Commit()
    {
        throw new NotImplementedException();
    }

    public void Insert(DNode node, BlockNode parent)
    {
        throw new NotImplementedException();
    }

    public void Insert(DNode node, DNode parent)
    {
        throw new NotImplementedException();
    }

    public void Delete(NodeId nodeId)
    {
        throw new NotImplementedException();
    }

    public void DeleteRange(NodeId? start, NodeId? end)
    {
        throw new NotImplementedException();
    }

    public void MoveRange(NodeId? start, NodeId? end, BlockNode targetParent, NodeId? targetOrigin)
    {
        throw new NotImplementedException();
    }

    public void MoveRange(NodeId? start, NodeId? end, DNode targetParent, NodeId? targetOrigin)
    {
        throw new NotImplementedException();
    }

    public void ReplaceNode(DNode node, Func<DNode, DNode> copyFactory)
    {
        throw new NotImplementedException();
    }

    public void ReplaceNodeRange(NodeId? start, NodeId? end, Func<DNode, DNode> copyFactory)
    {
        throw new NotImplementedException();
    }

    public void UpdateMark(NodeId? start, NodeId? end, MarkKey key, string value)
    {
        throw new NotImplementedException();
    }

    public void UpdateAttributes(DNode node, Action update)
    {
        throw new NotImplementedException();
    }

    public void AddCursorPosition(CursorTarget anchor)
    {
        throw new NotImplementedException();
    }

    public void AddCursorPosition(CursorTarget anchor, CursorTarget focus, SelectionDirection direction)
    {
        throw new NotImplementedException();
    }

    public void AddCursorPosition(CursorInfo cursorInfo)
    {
        throw new NotImplementedException();
    }

    public IReadOnlyDictionary<MarkKey, string> CalculateMarks(IReadOnlyDictionary<MarkKey, string> activeMarks)
    {
        throw new NotImplementedException();
    }

    public void NotifyNodeChange(DNode node)
    {
        changedNodes.Add(node);
    }
}