using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Interactions;

internal class NodeSelectionContext
{
    public required NodeId StartId { get; init; }
        
    public required DNode StartNode { get; init; }
        
    public required NodeId EndId { get; init; }
        
    public required DNode EndNode { get; init; }

    public DNode StartNodeParentBlock
    {
        get
        {
            field ??= StartNode is IBlockElement ? StartNode : StartNode.GetNearestBlock();
            return field;
        }
    }
    
    public DNode EndNodeParentBlock
    {
        get
        {
            field ??= EndNode is IBlockElement ? EndNode : EndNode.GetNearestBlock();
            return field;
        }
    }

    public bool IsInSameBlock()
    {
        return StartNodeParentBlock == EndNodeParentBlock;
    }

    public IEnumerable<DNode> GetBlocksInBetween()
    {
        var current = StartNodeParentBlock.NextSibling();
        var endParent = EndNodeParentBlock;
        while (current is not null && current != endParent)
        {
            yield return current;
            current = current.NextSibling();
        }
    }
    
    public static NodeSelectionContext Create(SelectionInfo selectionInfo, DScratchDocument document)
    {
        var (anchorOffset, rightAnchorOffset) = selectionInfo.GetConvertedOffsets();
        var (anchorId, rightAnchorId) = selectionInfo.GetConvertedNodeIds();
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
                    : (node.Parent!, node.Parent!.Id);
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
                : (node.Parent!, node.Parent!.Id);
        }
    }
}