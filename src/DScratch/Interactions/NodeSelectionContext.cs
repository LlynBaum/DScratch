using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Interactions;

internal class NodeSelectionContext
{
    public required NodeId StartId { get; init; }
        
    public required DNode StartNode { get; init; }
        
    public required NodeId EndId { get; init; }
        
    public required DNode EndNode { get; init; }

    public BlockNode StartNodeParentBlock
    {
        get
        {
            field ??= StartNode as BlockNode ?? StartNode.Parent;
            return field;
        }
    }
    
    public BlockNode EndNodeParentBlock
    {
        get
        {
            field ??= EndNode as BlockNode ?? EndNode.Parent;
            return field;
        }
    }

    public bool IsInSameBlock()
    {
        return StartNodeParentBlock == EndNodeParentBlock;
    }

    public IEnumerable<BlockNode> GetBlocksInBetween()
    {
        var current = StartNodeParentBlock.NextSibling();
        var endParent = EndNodeParentBlock;
        while (current is not null && current != endParent)
        {
            yield return current as BlockNode ?? throw new InvalidOperationException("Expected next node to be a 'BlockNode'.");
            current = current.NextSibling();
        }
    }
    
    public static NodeSelectionContext Create(CursorInfo cursorInfo, DScratchDocument document)
    {
        var (anchorOffset, rightAnchorOffset) = cursorInfo.GetConvertedOffsets();
        var (anchorId, rightAnchorId) = cursorInfo.GetConvertedNodeIds();
        var anchorNode = document.FindNode(anchorId);
        var rightAnchorNode = document.FindNode(rightAnchorId);

        var anchor = GetAnchor(anchorNode, anchorOffset);
        var rightAnchor = GetRightAnchor(rightAnchorNode, rightAnchorOffset);
        
        return new NodeSelectionContext
        {
            StartNode = anchor.node,
            StartId = anchor.nodeId,
            EndNode = rightAnchor.node,
            EndId = rightAnchor.nodeId
        };

        static (DNode node, NodeId nodeId) GetAnchor(DNode node, int offset)
        {
            var targetId = new NodeId(node.Id.Client, node.Id.Clock + offset);
            // Clock + offset overflows outside the Node range, mark this by selecting the parent (which is usually a Block Element).
            // This means, exclude this Parent Node and children from being modified.
            // This usually happens when the Anchor of the selection is at the very end of a Paragraph
            if (targetId.Clock > node.LastId.Clock)
            {
                return node.NextSibling() is { } nextSibling
                    ? (nextSibling, nextSibling.Id)
                    : (node.Parent, node.Parent.Id);
            }
            
            return (node, targetId);
        }
        
        static (DNode node, NodeId nodeId) GetRightAnchor(DNode node, int offset)
        {
            var targetId = new NodeId(node.Id.Client, node.Id.Clock + offset);
            if (targetId.Clock <= node.LastId.Clock)
            {
                return (node, targetId);
            }

            // if we don't have a next sibling, this means include the whole Parent node. We mark this by setting the node as the Parent (which is usually a Block Element)
            return node.NextSibling() is { } nextSibling
                ? (nextSibling, nextSibling.Id)
                : (node.Parent, node.Parent!.Id);
        }
    }
}