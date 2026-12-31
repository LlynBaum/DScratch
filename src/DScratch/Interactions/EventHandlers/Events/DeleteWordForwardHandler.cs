using DScratch.Interactions.EventHandlers.Common;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.EventHandlers.Events;

internal class DeleteWordForwardHandler(IDScratchService dScratchService) : EventWithSelectionBase(dScratchService)
{
    public const string EventName = "deleteWordForward";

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
        
        if (!Context.HasRightAnchor)
        {
            if (parent.NextActiveSibling() is not { } nextParent) return;
            if (nextParent is not BlockNode nextBlockNode) throw new InvalidOperationException("Expected next parent to be a 'BlockNode'.");
            
            transaction.MoveRange(nextBlockNode.FirstChild?.Id, null, parent, parent.LastChild?.LastId);
            transaction.Delete(nextBlockNode.Id);
            transaction.AddCursorPosition(parent.LastChild is { } lastChild
                ? CursorTarget.After(lastChild.LastId) 
                : CursorTarget.StartOf(parent.Id));
            
            return;
        }
        
        var endNodeId = GetDeleteEnd();
        transaction.DeleteRange(Context.RightAnchorNodeId, endNodeId);
        transaction.AddCursorPosition(CursorTarget.Before(Context.RightAnchorNodeId ?? endNodeId));
    }

    private NodeId GetDeleteEnd()
    {
        // TODO: I mean in theory we always get a TextNode at that point, but you never know, maybe it would be better to check that
        var walker = TreeWalker<TextLeaf>.StartFrom((TextLeaf)Context.RightAnchorNode!, Context.RightAnchorNode!.Parent);
        return DeleteWord(walker, Context.AnchorNodeId ?? Context.RightAnchorNodeId ?? throw new InvalidOperationException("At least one Anchor must have an value."));
    }

    private static NodeId DeleteWord(TreeWalker<TextLeaf> walker, NodeId anchorNodeId)
    {
        TextLeaf? prevNode = null;
        var characterOffset = (int)(anchorNodeId.Clock - walker.Node!.Id.Clock + 1);
        
        while (walker.Node is not null && characterOffset < walker.Node.Length && char.IsWhiteSpace(walker.Node.TextContent[characterOffset]))
        {
            if (characterOffset == walker.Node.Length - 1)
            {
                prevNode = walker.Node;
                walker.NextNode();
                characterOffset = 0;
            }
            characterOffset++;
        }

        while (walker.Node is not null && characterOffset < walker.Node.Length && !char.IsWhiteSpace(walker.Node.TextContent[characterOffset]))
        {
            if (characterOffset == walker.Node.Length - 1)
            {
                prevNode = walker.Node;
                walker.NextNode();
                characterOffset = 0;
            }
            characterOffset++;
        }

        if (walker.Node is null)
        {
            return prevNode!.Parent.LastId;
        }
        
        if (walker.Node.Length == characterOffset)
        {
            prevNode = walker.Node;
            var nextNode = walker.NextNode();
            return nextNode?.Id ?? prevNode.Parent.LastId;
        }

        return new NodeId(walker.Node.Id.Client, walker.Node.Id.Clock + characterOffset);
    }
}