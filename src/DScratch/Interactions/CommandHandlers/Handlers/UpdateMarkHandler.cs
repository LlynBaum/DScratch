using DScratch.Interactions.UserStates;
using DScratch.Marks;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers.Handlers;

public class UpdateMarkHandler(IDScratchService dScratchService, IUserStateService userStateService) : CommandBase<IMarkCommand>(dScratchService)
{
    protected override void Handle(ITransaction transaction, CursorInfo cursorInfo, IMarkCommand command)
    {
        if (cursorInfo.Direction is SelectionDirection.None)
        {
            var anchorNode = transaction.Document.FindNodeOrDefault(cursorInfo.AnchorNodeId);
            if (anchorNode is IBlockElement)
            {
                command.Execute(transaction, anchorNode, anchorNode.Id, anchorNode.NextSibling()?.Id);
            }
            else
            {
                command.AddPending(userStateService);
            }
        }
        else
        {
            HandleSelection(transaction, cursorInfo, command);
        }
    }

    private static void HandleSelection(
        ITransaction transaction,
        CursorInfo cursorInfo,
        IMarkCommand command)
    {
        var nodeSelection = NodeSelectionContext.Create(cursorInfo, transaction.Document);
        var anchor = transaction.Document.FindNode(cursorInfo.AnchorNodeId);

        if (nodeSelection.IsInSameBlock())
        {
            command.Execute(transaction, anchor, nodeSelection.StartId, nodeSelection.EndId);
        }
        else
        {
            if (nodeSelection.StartNode is not IBlockElement)
            {
                command.Execute(transaction, anchor, nodeSelection.StartId, null);
            }

            var startBlock = nodeSelection.GetBlocksInBetween().FirstOrDefault();
            if (startBlock is not null)
            {
                command.Execute(transaction, anchor, startBlock.Id, nodeSelection.EndNodeParentBlock.Id);
            }
            
            if (nodeSelection.EndNode is not IBlockElement)
            {
                command.Execute(transaction, anchor, null, nodeSelection.EndId);
            }
            else
            {
                command.Execute(transaction, anchor, nodeSelection.EndNode.FirstChild?.Id, null);
            }
        }
        
        var isBackward = cursorInfo.Direction == SelectionDirection.Backward;
        transaction.AddCursorPosition(new CursorInfo
        {
            Direction = cursorInfo.Direction,
            AnchorId = isBackward ? nodeSelection.EndId.Value : nodeSelection.StartId.Value,
            AnchorOffset = isBackward ? nodeSelection.EndNode.TextContent.Length : 0,
            FocusId = isBackward ? nodeSelection.StartId.Value : nodeSelection.EndId.Value,
            FocusOffset = isBackward ? 0 : nodeSelection.EndNode.TextContent.Length,
        });
    }
}
