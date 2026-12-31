using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Tests.Helpers.TestNodes;

public class TestBlockElementNode(NodeId id, NodeId? origin, NodeId? rightOrigin, List<DNode>? childNodes = null) 
    : BlockNode(id, origin, rightOrigin, childNodes)
{
    public static TestBlockElementNode Empty(NodeId? id = null)
    {
        return new TestBlockElementNode(id ?? new NodeId("", 0), null, null);
    }
}