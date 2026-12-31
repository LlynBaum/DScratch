using DScratch.Nodes.NodeTypes;

namespace DScratch.Nodes;

public class ParagraphNode(NodeId id, NodeId? origin, NodeId? rightOrigin, List<DNode>? childNodes = null)
    : BlockNode(id, origin, rightOrigin, childNodes);