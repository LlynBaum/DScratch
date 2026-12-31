namespace DScratch.Nodes;

public class TextNode(NodeId id, NodeId? origin, NodeId? rightOrigin, string content = "") 
    : TextBaseNode(id, origin, rightOrigin, content)
{
    protected override TextBaseNode CreateCopy(NodeId id, NodeId? origin, NodeId? rightOrigin, string content)
    {
        return new TextNode(id, origin, rightOrigin, content);
    }
}