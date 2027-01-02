using System.Collections.Frozen;
using DScratch.Interactions.EventHandlers.Common;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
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

        TextLeaf textLeaf;
        if (Context is { AnchorNode: LinkNode anchorLink, RightAnchorNode: LinkNode rightAnchorLink } && anchorLink.IsSameLink(rightAnchorLink))
        {
            textLeaf = transaction.NodeFactory.Link(
                origin: Context.AnchorNodeId,
                rightOrigin: Context.RightAnchorNodeId,
                value: keyPressInfo.Data,
                href: anchorLink.Href,
                target: anchorLink.Target,
                initMarks: marks);
        }
        else
        {
            textLeaf = transaction.NodeFactory.Text(
                origin: Context.AnchorNodeId,
                rightOrigin: Context.RightAnchorNodeId,
                value: keyPressInfo.Data,
                initMarks: marks);
        }
        
        transaction.Insert(textLeaf, Context.GetParent());
        transaction.AddCursorPosition(CursorTarget.After(textLeaf.LastId));
    }

    private IReadOnlyDictionary<MarkKey, string> GetMarks(ITransaction transaction)
    {
        var referenceNode = Context.AnchorNode ?? Context.RightAnchorNode ?? Context.GetParent().FirstChild;
        return transaction.CalculateMarks(referenceNode?.Marks ?? FrozenDictionary<MarkKey, string>.Empty);
    }
}