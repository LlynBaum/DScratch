using DScratch.Interactions.EventHandlers.Common;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.EventHandlers.Events;

internal class DeleteContentForwardHandler(IDScratchService dScratchService) : EventWithSelectionBase(dScratchService)
{
    public const string EventName = "deleteContentForward";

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
            
            if (!parent.ActiveChildNodes.Any())
            {
                transaction.Delete(parent.Id);
                transaction.AddCursorPosition(CursorTarget.StartOf(nextParent.Id));
                return;
            }
            
            transaction.MoveRange(nextBlockNode.FirstChild?.Id, null, parent, parent.LastChild?.LastId);
            transaction.Delete(nextBlockNode.Id);
            transaction.AddCursorPosition(parent.LastChild is { } lastChild
                ? CursorTarget.After(lastChild.LastId) 
                : CursorTarget.StartOf(parent.Id));
            
            return;
        }
        
        transaction.Delete(Context.RightAnchorNodeId.Value);
        transaction.AddCursorPosition(CursorTarget.Before(Context.RightAnchorNodeId.Value));
    }
}