using DScratch.Nodes.NodeTypes;

namespace DScratch.Nodes;

public class LinkNode(NodeId id, NodeId? origin, NodeId? rightOrigin, string href, string target, string content = "") 
    : TextLeaf(id, origin, rightOrigin, content)
{
    public string Href { get; private set; } = href;

    public string Target { get; private set; } = target;

    public Action CreateUpdate(string? commandHref, string? commandTarget)
    {
        return () =>
        {
            Href = commandHref ?? Href;
            Target = commandTarget ?? Target;
        };
    }
    
    protected override TextLeaf CreateCopy(NodeId id, NodeId? origin, NodeId? rightOrigin, string content)
    {
        return new LinkNode(id, origin, rightOrigin, Href, Target, content);
    }

    public bool IsSameLink(LinkNode other)
    {
        return other.Href == Href && other.Target == Target;
    }
}