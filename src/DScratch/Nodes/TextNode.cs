using DScratch.Nodes.NodeTypes;

namespace DScratch.Nodes;

public class TextNode(NodeId id, NodeId? origin, NodeId? rightOrigin, string content = "") 
    : TextLeaf(id, origin, rightOrigin, content)
{
    protected override TextLeaf CreateCopy(NodeId id, NodeId? origin, NodeId? rightOrigin, string content)
    {
        return new TextNode(id, origin, rightOrigin, content);
    }
}