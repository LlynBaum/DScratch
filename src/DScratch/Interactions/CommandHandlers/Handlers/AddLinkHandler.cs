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
        if (target is BlockNode blockNode)
        {
            CreateLink(null, null, blockNode);
            return;
        }
        
        var (linkOrigin, linkRightOrigin) = GetOrigins(target, cursorInfo.AnchorOffset);
        CreateLink(linkOrigin, linkRightOrigin, target.Parent);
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

        void CreateLink(NodeId? origin, NodeId? rightOrigin, BlockNode parent)
        {
            var linkNode = transaction.NodeFactory.Link(origin, rightOrigin, command.DisplayText, command.Href, command.Target);
            transaction.Insert(linkNode, parent);
            transaction.AddCursorPosition(CursorTarget.After(linkNode.LastId));
        }
    }

    private static void HandleSelection(ITransaction transaction, NodeSelectionContext context, AddLinkCommand command)
    {
        DNode? lastLink = null;
        
        if (context.StartNode is not BlockNode)
        {
            transaction.ReplaceNodeRange(context.StartId, null, CopyFactory);
            lastLink = context.StartNodeParentBlock;
        }
        
        foreach (var currentBlock in context.GetBlocksInBetween())
        {
            transaction.ReplaceNodeRange(currentBlock.FirstChild?.Id, null, CopyFactory);
            lastLink = currentBlock;
        }

        if (context.EndNode is not BlockNode)
        {
            transaction.ReplaceNodeRange(null, context.EndId, CopyFactory);
            lastLink = context.EndNode;
        }

        transaction.AddCursorPosition(lastLink is not null 
            ? CursorTarget.EndOf(lastLink.Id) 
            : CursorTarget.StartOf(context.EndNode.Id));
        return;

        DNode CopyFactory(DNode node)
        {
            if (node is not TextLeaf textLeaf)
            {
                throw new InvalidOperationException($"Can not convert '{node.GetType().Name}' to a Link, since it is not a '{nameof(TextLeaf)}'");
            }
            
            return transaction.NodeFactory.LinkFrom(textLeaf, command.Href, command.Target);
        } 
    }

    private static void HandleSimpleSelection(ITransaction transaction, NodeSelectionContext context, AddLinkCommand command)
    {
        transaction.ReplaceNodeRange(context.StartId, context.EndId, CopyFactory);
        transaction.AddCursorPosition(context.EndNode is BlockNode 
            ? CursorTarget.EndOf(context.EndId)
            : CursorTarget.Before(context.EndId));
        return;
        
        DNode CopyFactory(DNode node)
        {
            if (node is not TextLeaf textLeaf)
            {
                throw new InvalidOperationException($"Can not convert '{node.GetType().Name}' to a Link, since it is not a '{nameof(TextLeaf)}'");
            }
            
            return transaction.NodeFactory.LinkFrom(textLeaf, command.Href, command.Target);
        } 
    }
}