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
        if (IsInsertInLink())
        {
            var anchorLink = (LinkNode)Context.AnchorNode!;
            textLeaf = transaction.NodeFactory.Link(
                Context.AnchorNodeId,
                Context.RightAnchorNodeId,
                keyPressInfo.Data,
                anchorLink.Href,
                anchorLink.Target,
                marks);
        }
        else
        {
            textLeaf = transaction.NodeFactory.Text(
                Context.AnchorNodeId,
                Context.RightAnchorNodeId,
                keyPressInfo.Data,
                marks);
        }

        transaction.Insert(textLeaf, Context.GetParent());
        transaction.AddCursorPosition(CursorTarget.After(textLeaf.LastId));
    }

    private IReadOnlyDictionary<MarkKey, string> GetMarks(ITransaction transaction)
    {
        var referenceNode = Context.AnchorNode ?? Context.RightAnchorNode ?? Context.GetParent().FirstChild;
        return transaction.CalculateMarks(referenceNode?.Marks ?? FrozenDictionary<MarkKey, string>.Empty);
    }

    private bool IsInsertInLink()
    {
        return Context is
               {
                   AnchorNode: LinkNode { IsDeleted: false } anchorLink,
                   RightAnchorNode: LinkNode { IsDeleted: false } rightAnchorLink
               }
               && anchorLink.IsSameLink(rightAnchorLink);
    }
}