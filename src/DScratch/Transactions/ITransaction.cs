using DScratch.Interactions;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions.Cursor;

namespace DScratch.Transactions;

public interface ITransaction
{
    DScratchDocument Document { get; }
    
    DNode Root { get; }
    
    INodeFactory NodeFactory { get; }

    internal TransactionResult Commit();

    void Insert(DNode node, BlockNode parent);

    void Delete(NodeId nodeId);
    
    void DeleteRange(NodeId? start, NodeId? end);
    
    void MoveRange(NodeId? start, NodeId? end, BlockNode targetParent, NodeId? targetOrigin);

    void ReplaceNode(DNode node, Func<DNode, DNode> copyFactory); // TODO: remove, will be fully replace by range. Even BlockTypeSwitch can be done with range
    
    void ReplaceNodeRange(NodeId? start, NodeId? end, Func<DNode, DNode> copyFactory);
    
    void UpdateMark(NodeId? start, NodeId? end, MarkKey key, string value);
    
    void UpdateAttributes(DNode node, Action update);
    
    void AddCursorPosition(CursorTarget anchor);
    
    void AddCursorPosition(CursorTarget anchor, CursorTarget focus, SelectionDirection direction);

    void AddCursorPosition(CursorInfo cursorInfo);

    IReadOnlyDictionary<MarkKey, string> CalculateMarks(IReadOnlyDictionary<MarkKey, string> activeMarks);
}