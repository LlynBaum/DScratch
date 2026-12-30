using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.CommandHandlers.Handlers;

public class AddLinkHandler(IDScratchService dScratchService) : CommandBase<AddLinkCommand>(dScratchService)
{
    protected override void Handle(ITransaction transaction, CursorInfo cursorInfo, AddLinkCommand command)
    {
        if (cursorInfo.Direction is SelectionDirection.None)
        {
            InsertWithDisplayText(transaction, cursorInfo, command);
            return;
        }

        var nodeSelectionContext = NodeSelectionContext.Create(cursorInfo, transaction.Document);

        if (nodeSelectionContext.IsInSameBlock())
        {
            HandleSimpleSelection(transaction, nodeSelectionContext, command);
        }
        else
        {
            HandleSelection(transaction, nodeSelectionContext, command);
        }
    }

    // TODO: fix inserts, to be like the others
    private static void InsertWithDisplayText(ITransaction transaction, CursorInfo cursorInfo, AddLinkCommand command)
    {
        if (string.IsNullOrEmpty(command.DisplayText))
        {
            throw new ArgumentException("Expected to have a DisplayText with SelectionDirection None.");
        }
        
        var target = transaction.Document.FindNode(cursorInfo.AnchorNodeId);
        if (target is IBlockElement)
        {
            CreateLink(null, null, target);
            return;
        }
        
        var linkOrigin = GetLinkAnchor(target, cursorInfo.AnchorOffset - 1);
        var linkRightOrigin = GetLinkRightAnchor(target, cursorInfo.AnchorOffset);
        CreateLink(linkOrigin, linkRightOrigin, target.Parent!);
        return;
        
        static NodeId? GetLinkAnchor(DNode node, int offset)
        {
            var targetId = new NodeId(node.Id.Client, node.Id.Clock + offset);
            if (targetId.Clock >= node.Id.Clock)
            {
                return targetId;
            }
            
            return node.PreviousSibling() is { } previousSibling
                ? previousSibling.LastId
                : null;
        }
        
        static NodeId? GetLinkRightAnchor(DNode node, int offset)
        {
            var targetId = new NodeId(node.Id.Client, node.Id.Clock + offset);
            if (targetId.Clock <= node.LastId.Clock)
            {
                return targetId;
            }

            return node.NextSibling() is { } nextSibling
                ? nextSibling.Id
                : null;
        }

        void CreateLink(NodeId? origin, NodeId? rightOrigin, DNode parent)
        {
            var linkNode = transaction.NodeFactory.LinkNode(origin, rightOrigin, command.Href, command.Target);
            var text = transaction.NodeFactory.String(command.DisplayText, null, null);
            transaction.Insert(linkNode, parent);
            transaction.Insert(text, linkNode);
            transaction.AddCursorPosition(CursorTarget.After(text.LastId));
        }
    }

    private static void HandleSelection(ITransaction transaction, NodeSelectionContext context, AddLinkCommand command)
    {
        var startLink = transaction.NodeFactory.LinkNode(context.StartNode.GetPreviousNodeId(context.StartId), context.StartId, command.Href, command.Target);
        transaction.Insert(startLink, context.StartNodeParentBlock);
        transaction.MoveRange(context.StartId, null, startLink, null);
        
        foreach (var currentBlock in context.GetBlocksInBetween())
        {
            var link = transaction.NodeFactory.LinkNode(null, currentBlock.FirstChild?.Id, command.Href, command.Target);
            transaction.Insert(link, currentBlock);
            transaction.MoveRange(currentBlock.FirstChild?.Id, null, link, null);
        }

        var moveStart = context.EndNodeParentBlock.FirstChild?.Id;
        var endLink = transaction.NodeFactory.LinkNode(null, moveStart, command.Href, command.Target);
        transaction.Insert(endLink, context.EndNodeParentBlock);
        transaction.MoveRange(moveStart, context.EndId, endLink, null);

        transaction.AddCursorPosition(CursorTarget.EndOf(endLink.Id));
    }

    private static void HandleSimpleSelection(ITransaction transaction, NodeSelectionContext context, AddLinkCommand command)
    {
        var origin = context.StartNode.GetPreviousNodeId(context.StartId);
        
        var linkNode = transaction.NodeFactory.LinkNode(origin, context.StartId, command.Href, command.Target);
        transaction.Insert(linkNode, context.StartNodeParentBlock);
        transaction.MoveRange(context.StartId, context.EndId, linkNode, null);
        transaction.AddCursorPosition(CursorTarget.EndOf(linkNode.Id));
    }
}