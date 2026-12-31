using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch;

internal class DNodeFactory(INodeIdGenerator nodeIdGenerator) : INodeFactory
{
    public INodeIdGenerator NodeIdGenerator => nodeIdGenerator;
    
    public ParagraphNode Paragraph(DNode? origin, DNode? rightOrigin, IReadOnlyDictionary<MarkKey, string>? initMarks = null)
    {
        var node = new ParagraphNode(nodeIdGenerator.GetNextId(), origin?.LastId, rightOrigin?.Id);
        if(initMarks is not null) node.CopyMarks(initMarks);
        return node;
    }
    
    public ParagraphNode ParagraphFrom(DNode node)
    {
        return new ParagraphNode(node.Id, node.Origin, node.RightOrigin, node is BlockNode blockNode ? [.. blockNode.ChildNodes] : null);
    }
    
    public HeadingNode Heading(HeadingLevel headingLevel, DNode? origin, DNode? rightOrigin, IReadOnlyDictionary<MarkKey, string>? initMarks = null)
    {
        var node = new HeadingNode(headingLevel, nodeIdGenerator.GetNextId(), origin?.LastId, rightOrigin?.Id);
        if(initMarks is not null) node.CopyMarks(initMarks);
        return node;
    }

    public HeadingNode HeadingFrom(DNode node, HeadingLevel headingLevel)
    {
        return new HeadingNode(headingLevel, node.Id, node.Origin, node.RightOrigin, node is BlockNode blockNode ? [.. blockNode.ChildNodes] : null);
    }

    public LinkNode LinkNode(NodeId? origin, NodeId? rightOrigin, string value, string href, string target, IReadOnlyDictionary<MarkKey, string>? initMarks = null)
    {
        if (value.Length == 0)
        {
            throw new InvalidOperationException("A TextNode must have at least 1 character.");
        }
        
        var nodeId = nodeIdGenerator.TakeIds(value.Length);
        var linkNode = new LinkNode(nodeId, origin, rightOrigin, href, target);
        linkNode.AddText(value);
        if(initMarks is not null) linkNode.CopyMarks(initMarks);
        return linkNode;
    }

    public TextNode String(NodeId? origin, NodeId? rightOrigin, string value, IReadOnlyDictionary<MarkKey, string>? initMarks = null)
    {
        if (value.Length == 0)
        {
            throw new InvalidOperationException("A TextNode must have at least 1 character.");
        }
        
        var nodeId = nodeIdGenerator.TakeIds(value.Length);
        var textNode = new TextNode(nodeId, origin, rightOrigin);
        textNode.AddText(value);
        if(initMarks is not null) textNode.CopyMarks(initMarks);
        return textNode;
    }
}