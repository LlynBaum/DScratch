using DScratch.Interactions.EventHandlers.Common;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.EventHandlers.Events;

internal class DeleteContentBackwardHandler(IDScratchService dScratchService) : EventWithSelectionBase(dScratchService)
{
    public const string EventName = "deleteContentBackward";
    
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

            if (!prevParent.ActiveChildNodes.Any())
            {
                transaction.Delete(prevParent.Id);
                transaction.AddCursorPosition(CursorTarget.StartOf(parent.Id));
                return;
            }
            
            transaction.MoveRange(parent.FirstChild?.Id, null, prevParent, prevParent.LastChild?.LastId);
            transaction.Delete(parent.Id);
            transaction.AddCursorPosition(prevParent.LastChild is { } lastChild
                ? CursorTarget.After(lastChild.LastId) 
                : CursorTarget.StartOf(prevParent.Id));
            
            return;
        }
        
        transaction.Delete(Context.AnchorNodeId.Value);
        transaction.AddCursorPosition(CursorTarget.Before(Context.AnchorNodeId.Value));
    }
}