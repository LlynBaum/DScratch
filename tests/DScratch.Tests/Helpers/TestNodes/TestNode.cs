using DScratch.Nodes;

namespace DScratch.Tests.Helpers.TestNodes;

public class TestNode(NodeId id, NodeId? origin, NodeId? rightOrigin) 
    : DNode(id, origin, rightOrigin)
{
    public static TestNode Empty(NodeId? id = null)
    {
        return new TestNode(id ?? new NodeId("", 0), null, null);
    }
}