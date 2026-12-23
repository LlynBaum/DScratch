using DScratch.Interactions;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Tests.Helpers;

internal class TestTransactionFake : ITransaction, IRunningTransaction
{
    public TestTransactionFake()
    {
        NodeFactory = new DNodeFactory(new TestNodeIdGenerator());
    }
    
    public TestTransactionFake(INodeIdGenerator nodeIdGenerator)
    {
        NodeFactory = new DNodeFactory(nodeIdGenerator);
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

    public void MoveRange(NodeId? start, NodeId? end, DNode targetParent, NodeId? targetOrigin)
    {
        throw new NotImplementedException();
    }

    public void ReplaceNode(DNode node, Func<DNode, DNode> copyFactory)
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

    public void AddCursorPosition(DNode node, int offset)
    {
        throw new NotImplementedException();
    }

    public void AddCursorPosition(SelectionInfo selectionInfo)
    {
        throw new NotImplementedException();
    }

    public void AddCursorPosition(Func<SelectionInfo> selectionInfo)
    {
        throw new NotImplementedException();
    }

    public TextNode SplitText(TextNode node, int offset)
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