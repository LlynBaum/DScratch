using DScratch.Nodes.NodeTypes;

namespace DScratch.Nodes;

public class HeadingNode(HeadingLevel headingLevel, NodeId id, NodeId? origin, NodeId? rightOrigin, List<DNode>? childNodes = null) 
    : BlockNode(id, origin, rightOrigin, childNodes)
{
    public HeadingLevel HeadingLevel { get; } = headingLevel;
}