using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;

namespace DScratch.Interactions.EventHandlers.Common;

internal static class DeleteSelection
{
    public static void Handle(SelectionInfo selectionInfo, ITransaction transaction, EventHandlerContext context)
    {
        var nodeSelection = NodeSelectionContext.Create(selectionInfo, transaction.Document);
        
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

    private static void DeleteAndMerge(NodeSelectionContext nodeSelection, ITransaction transaction)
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
            transaction.DeleteRange(null, nodeSelection.EndId);
            transaction.MoveRange(nodeSelection.EndId, null, nodeSelection.StartNodeParentBlock, nodeSelection.StartNodeParentBlock.LastChild?.LastId);
        }
        
        transaction.Delete(nodeSelection.EndNodeParentBlock.Id);
    }
    
    private static void SetContextAnchors(EventHandlerContext context, NodeSelectionContext nodeSelection)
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
}