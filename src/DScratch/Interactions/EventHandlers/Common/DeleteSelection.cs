using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;

namespace DScratch.Interactions.EventHandlers.Common;

internal static class DeleteSelection
{
    public static void Handle(KeyPressInfo keyPressInfo, ITransaction transaction, EventHandlerContext context)
    {
        var nodeSelection = SearchSelectedNodes(keyPressInfo, transaction);
        
        if (nodeSelection.IsInSameBlock())
        {
            transaction.DeleteRange(nodeSelection.StartId, nodeSelection.EndId);
        }
        else
        {
            DeleteAndMerge(nodeSelection, transaction);
        }
        
        SetContextAnchors(context, nodeSelection);
    }
    
    private static NodeSelection SearchSelectedNodes(KeyPressInfo keyPressInfo, ITransaction transaction)
    {
        var (anchorOffset, rightAnchorOffset) = keyPressInfo.Selection!.GetConvertedOffsets();
        var (anchorId, rightAnchorId) = keyPressInfo.Selection.GetConvertedNodeIds();
        var anchorNode = transaction.Document.FindNode(anchorId);
        var rightAnchorNode = transaction.Document.FindNode(rightAnchorId);

        var anchor = GetAnchor(anchorNode, anchorOffset);
        var rightAnchor = GetRightAnchor(rightAnchorNode, rightAnchorOffset);
        
        return new NodeSelection
        {
            StartNode = anchor.node,
            StartId = anchor.nodeId,
            EndNode = rightAnchor.node,
            EndId = rightAnchor.nodeId
        };

        static (DNode node, NodeId nodeId) GetAnchor(DNode node, int offset)
        {
            var targetId = new NodeId(node.Id.Client, node.Id.Clock + offset);
            if (targetId.Clock > node.LastId.Clock)
            {
                return (node.Parent!, node.Parent!.Id);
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

            return node.NextSibling() is { } nextSibling
                ? (nextSibling, nextSibling.Id)
                : (node.Parent!, node.Parent!.Id);
        }
    }

    private static void DeleteAndMerge(NodeSelection nodeSelection, ITransaction transaction)
    {
        if (nodeSelection.StartNode is not IBlockElement)
        {
            transaction.DeleteRange(nodeSelection.StartId, null);
        }
        
        foreach (var node in nodeSelection.GetBlocksInBetween())
        {
            transaction.Delete(node.Id);
        }
        
        if (nodeSelection.EndNode is not IBlockElement)
        {
            transaction.DeleteRange(nodeSelection.EndNodeParentBlock.FirstChild?.Id, nodeSelection.EndId);
            transaction.MoveRange(nodeSelection.EndId, null, nodeSelection.StartNodeParentBlock, nodeSelection.StartNodeParentBlock.LastChild?.LastId);
        }
        
        transaction.Delete(nodeSelection.EndNodeParentBlock.Id);
    }
    
    private static void SetContextAnchors(EventHandlerContext context, NodeSelection nodeSelection)
    {
        if (nodeSelection.StartNode is IBlockElement && nodeSelection.StartNode.LastChild is { } lastChild)
        {
            var contextAnchorId = new NodeId(lastChild.Id.Client, lastChild.LastId.Clock);
            context.SetAnchors(lastChild, contextAnchorId);
            return;
        }
        
        if (nodeSelection.StartNode.Id != nodeSelection.StartId)
        {
            var contextAnchorId = new NodeId(nodeSelection.StartId.Client, nodeSelection.StartId.Clock - 1);
            context.SetAnchors(nodeSelection.StartNode, contextAnchorId);
        }
        else
        {
            var previousNode = nodeSelection.StartNode.PreviousSibling();
            if (previousNode is not null)
            {
                context.SetAnchors(previousNode, previousNode.LastId);
            }
            else
            {
                context.SetRightAnchor(nodeSelection.StartNode);
            }
        }
    }
    
    private class NodeSelection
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
    }
}