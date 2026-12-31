using DScratch.Nodes.NodeTypes;

namespace DScratch.Nodes;

public class ParagraphNode(NodeId id, NodeId? origin, NodeId? rightOrigin, List<DNode>? childNodes = null)
    : DNode(id, origin, rightOrigin, childNodes), IBlockElement
{
    internal override void InsertChild(DNode node)
    {
        if (node is not TextBaseNode)
        {
            throw new InvalidOperationException("Can only insert text or inline elements into block node.");
        }
        
        base.InsertChild(node);
    }
}