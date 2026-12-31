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
        
        var (linkOrigin, linkRightOrigin) = GetOrigins(target, cursorInfo.AnchorOffset);
        CreateLink(linkOrigin, linkRightOrigin, target.Parent!);
        return;
        
        static (NodeId?, NodeId?) GetOrigins(DNode node, int offset)
        {
            var targetId = new NodeId(node.Id.Client, node.Id.Clock + offset);
            if (targetId.Clock <= node.LastId.Clock)
            {
                return (node.GetPreviousNodeId(targetId), targetId);
            }

            return node.NextSibling() is { } nextSibling
                ? (node.LastId, nextSibling.Id)
                : (node.LastId, null);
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
        DNode? lastLink = null;
        
        if (context.StartNode is not IBlockElement)
        {
            var startLink = transaction.NodeFactory.LinkNode(context.StartNode.GetPreviousNodeId(context.StartId), context.StartId, command.Href, command.Target);
            transaction.Insert(startLink, context.StartNodeParentBlock);
            transaction.MoveRange(context.StartId, null, startLink, null);

            lastLink = startLink;
        }
        
        foreach (var currentBlock in context.GetBlocksInBetween())
        {
            var link = transaction.NodeFactory.LinkNode(null, currentBlock.FirstChild?.Id, command.Href, command.Target);
            transaction.Insert(link, currentBlock);
            transaction.MoveRange(currentBlock.FirstChild?.Id, null, link, null);

            lastLink = link;
        }

        if (context.EndNode is not IBlockElement)
        {
            var moveStart = context.EndNodeParentBlock.FirstChild?.Id;
            var endLink = transaction.NodeFactory.LinkNode(null, moveStart, command.Href, command.Target);
            transaction.Insert(endLink, context.EndNodeParentBlock);
            transaction.MoveRange(moveStart, context.EndId, endLink, null);

            lastLink = endLink;
        }

        transaction.AddCursorPosition(lastLink is not null 
            ? CursorTarget.EndOf(lastLink.Id) 
            : CursorTarget.StartOf(context.EndNode.Id));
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