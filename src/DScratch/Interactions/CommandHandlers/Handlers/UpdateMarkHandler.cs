using DScratch.Interactions.UserStates;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers.Handlers;

public class UpdateMarkHandler(IDScratchService dScratchService, IUserStateService userStateService) : CommandBase<IMarkCommand>(dScratchService)
{
    protected override void Handle(ITransaction transaction, SelectionInfo selectionInfo, IMarkCommand command)
    {
        if (selectionInfo.Direction is SelectionDirection.None)
        {
            var anchorNode = transaction.Document.FindNodeOrDefault(selectionInfo.AnchorNodeId);
            if (anchorNode is IBlockElement)
            {
                command.Execute(transaction, anchorNode, anchorNode.Id, anchorNode.LastId);
            }
            else
            {
                command.AddPending(userStateService);
            }
        }
        else
        {
            HandleSelection(transaction, selectionInfo, command);
        }
    }

    private static void HandleSelection(
        ITransaction transaction,
        SelectionInfo selectionInfo,
        IMarkCommand command)
    {
        var (start, end) = GetSelectedRange(transaction, selectionInfo);
        var anchor = transaction.Document.FindNode(selectionInfo.AnchorNodeId);
        command.Execute(transaction, anchor, start, end);
        transaction.AddCursorPosition(selectionInfo);
    }

    private static (NodeId? start, NodeId? end) GetSelectedRange(ITransaction transaction, SelectionInfo selectionInfo)
    {
        var (originId, rightOriginId) = selectionInfo.GetConvertedNodeIds();
        var origin = transaction.Document.FindNode(originId);
        var rightOrigin = transaction.Document.FindNode(rightOriginId);
        
        var (originOffset, rightOriginOffset) = selectionInfo.GetConvertedOffsets();
        var anchor = GetAnchor(origin, originOffset);
        var rightAnchor = GetRightAnchor(rightOrigin, rightOriginOffset);

        NodeId? leftOriginId;
        if (anchor.node.Id.Clock != anchor.nodeId.Clock)
        {
            leftOriginId = new NodeId(anchor.nodeId.Client, anchor.nodeId.Clock - 1);
        }
        else
        {
            leftOriginId = anchor.node.PreviousSibling()?.LastId;
        }

        return (leftOriginId, rightAnchor.nodeId);
    }
    
    private static (DNode node, NodeId nodeId) GetAnchor(DNode node, int offset)
    {
        return (node, new NodeId(node.Id.Client, node.Id.Clock + offset));
    }
        
    private static (DNode node, NodeId nodeId) GetRightAnchor(DNode node, int offset)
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
