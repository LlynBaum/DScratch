using DScratch.Interactions;
using DScratch.Marks;
using DScratch.Nodes;

namespace DScratch.Transactions;

public interface ITransaction
{
    DScratchDocument Document { get; }
    
    DNode Root { get; }
    
    INodeFactory NodeFactory { get; }

    internal TransactionResult Commit();

    void Insert(DNode node, DNode parent);

    void Delete(NodeId nodeId);
    
    void DeleteRange(NodeId? start, NodeId? end);
    
    void MoveRange(NodeId? start, NodeId? end, DNode targetParent, NodeId? targetOrigin);

    void ReplaceNode(DNode node, Func<DNode, DNode> copyFactory);
    
    void UpdateMark(NodeId? start, NodeId? end, MarkKey key, string value);
    
    void UpdateAttributes(DNode node, Action update);
    
    void AddCursorPosition(DNode node, int offset);
    
    void AddCursorPosition(SelectionInfo selectionInfo);
    
    void AddCursorPosition(Func<SelectionInfo> selectionInfo);

    TextNode? SplitText(TextNode node, int offset);

    IReadOnlyDictionary<MarkKey, string> CalculateMarks(IReadOnlyDictionary<MarkKey, string> activeMarks);
}