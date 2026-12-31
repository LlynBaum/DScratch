using System.Collections.Frozen;
using DScratch.Interactions.EventHandlers.Common;
using DScratch.Marks;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.EventHandlers.Events;

internal class InsertTextHandler(IDScratchService dScratchService) : EventWithSelectionBase(dScratchService)
{
    public const string EventName = "insertText";

    protected override void HandleEvent(KeyPressInfo keyPressInfo, ITransaction transaction)
    {
        if (string.IsNullOrEmpty(keyPressInfo.Data))
        {
            transaction.AddCursorPosition(CursorTarget.StartOf(Context.HasAnchor 
                ? Context.AnchorNodeId.Value 
                : Context.GetParent().Id));
            return;
        }
        
        var marks = GetMarks(transaction);
        var textNode = transaction.NodeFactory.String( // TODO: Check if within a LinkNode then create a Link as well
            origin: Context.AnchorNodeId,
            rightOrigin: Context.RightAnchorNodeId,
            value: keyPressInfo.Data,
            initMarks: marks);
        transaction.Insert(textNode, Context.GetParent());
        transaction.AddCursorPosition(CursorTarget.After(textNode.LastId));
    }

    private IReadOnlyDictionary<MarkKey, string> GetMarks(ITransaction transaction)
    {
        var referenceNode = Context.AnchorNode ?? Context.RightAnchorNode ?? Context.GetParent().FirstChild;
        return transaction.CalculateMarks(referenceNode?.Marks ?? FrozenDictionary<MarkKey, string>.Empty);
    }
}