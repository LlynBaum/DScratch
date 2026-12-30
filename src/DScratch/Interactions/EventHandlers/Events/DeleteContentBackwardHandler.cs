using DScratch.Interactions.EventHandlers.Common;
using DScratch.Nodes;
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
            transaction.AddCursorPosition(CursorTarget.StartOf(Context.HasAnchor 
                ? Context.AnchorNodeId.Value 
                : Context.GetParent().Id));
            return;
        }
        
        var parent = Context.GetParent();
        if (parent.Id.IsRoot) return; // Protect against inputs where Anchor Nodes are already a Block Element
        
        if (!Context.HasAnchor)
        {
            if (parent.PreviousActiveSibling() is not { } prevParent) return;
            
            transaction.MoveRange(parent.FirstChild?.Id, null, prevParent, prevParent.LastChild?.LastId);
            transaction.Delete(parent.Id);
            transaction.AddCursorPosition(CursorTarget.EndOf(prevParent.Id));
            return;
        }
        
        transaction.Delete(Context.AnchorNodeId.Value);
        transaction.AddCursorPosition(CursorTarget.Before(Context.AnchorNodeId.Value));
    }
}