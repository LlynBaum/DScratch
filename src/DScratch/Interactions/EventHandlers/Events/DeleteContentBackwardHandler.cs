using DScratch.Interactions.EventHandlers.Common;
using DScratch.Nodes.NodeTypes;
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
        
        transaction.Delete(Context.AnchorNodeId.Value);
        transaction.AddCursorPosition(CursorTarget.Before(Context.AnchorNodeId.Value));
    }
}