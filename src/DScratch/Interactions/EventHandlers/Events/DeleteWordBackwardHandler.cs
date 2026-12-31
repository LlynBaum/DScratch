using DScratch.Interactions.EventHandlers.Common;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.EventHandlers.Events;

internal class DeleteWordBackwardHandler(IDScratchService dScratchService) : EventWithSelectionBase(dScratchService)
{
    public const string EventName = "deleteWordBackward";

    protected override void HandleEvent(KeyPressInfo keyPressInfo, ITransaction transaction)
    {
        // Already handled by DeleteSelection
        if (keyPressInfo.CursorInfo!.Direction is not SelectionDirection.None)
        {
            transaction.AddCursorPosition(Context.HasAnchor
                ? CursorTarget.After(Context.AnchorNodeId.Value)
                : CursorTarget.StartOf(Context.GetParent().Id));
            
            return;
        }
        
        var parent = Context.GetParent();
        if (parent.Id.IsRoot) return; // Protect against inputs where Anchor Nodes are already a Block Element
        
        if (!Context.HasAnchor)
        {
            if (parent.PreviousActiveSibling() is not { } prevParent) return;
            if (prevParent is not BlockNode prevBlockNode) throw new InvalidOperationException("Expected previous parent to be a 'BlockNode'.");
            
            if (!prevBlockNode.ActiveChildNodes.Any())
            {
                transaction.Delete(prevBlockNode.Id);
                transaction.AddCursorPosition(CursorTarget.StartOf(parent.Id));
                return;
            }
            
            transaction.MoveRange(parent.FirstChild?.Id, null, prevBlockNode, prevBlockNode.LastChild?.LastId);
            transaction.Delete(parent.Id);
            transaction.AddCursorPosition(prevBlockNode.LastChild is { } lastChild
                ? CursorTarget.After(lastChild.LastId) 
                : CursorTarget.StartOf(prevBlockNode.Id));
            
            return;
        }
        
        var startNodeId = GetDeleteStart();
        transaction.DeleteRange(startNodeId, Context.RightAnchorNodeId);
        transaction.AddCursorPosition(CursorTarget.Before(startNodeId));
    }

    private NodeId GetDeleteStart()
    {
        // TODO: I mean in theory we always get a TextNode at that point, but you never know, maybe it would be better to check that
        var walker = TreeWalker<TextLeaf>.StartFrom((TextLeaf)Context.AnchorNode!, Context.AnchorNode!.Parent);
        return DeleteWord(walker, Context.AnchorNodeId ?? Context.RightAnchorNodeId ?? throw new InvalidOperationException("At least one Anchor must have an value."));
    }

    private static NodeId DeleteWord(TreeWalker<TextLeaf> walker, NodeId anchorNodeId)
    {
        TextLeaf? prevNode = null;
        var characterOffset = (int)(anchorNodeId.Clock - walker.Node!.Id.Clock);
        
        while (characterOffset >= 0 && walker.Node is not null && char.IsWhiteSpace(walker.Node.TextContent[characterOffset]))
        {
            if (characterOffset == 0)
            {
                prevNode = walker.Node;
                walker.MovePrevious();
                characterOffset = walker.Node?.Length ?? 0;
            }
            characterOffset--;
        }

        while (characterOffset >= 0 && walker.Node is not null && !char.IsWhiteSpace(walker.Node.TextContent[characterOffset]))
        {
            if (characterOffset == 0)
            {
                prevNode = walker.Node;
                walker.MovePrevious();
                characterOffset = walker.Node?.Length ?? 0;
            }
            characterOffset--;
        }

        return walker.Node is not null
            ? new NodeId(walker.Node.Id.Client, walker.Node.Id.Clock + characterOffset + 1)
            : prevNode!.Id;
    }
}