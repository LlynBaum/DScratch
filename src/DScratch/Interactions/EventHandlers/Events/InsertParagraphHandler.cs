using DScratch.Interactions.EventHandlers.Common;
using DScratch.Marks;
using DScratch.Transactions;
using DScratch.Transactions.Cursor;

namespace DScratch.Interactions.EventHandlers.Events;

internal class InsertParagraphHandler(IDScratchService dScratchService) : EventWithSelectionBase(dScratchService)
{
    public const string EventName = "insertParagraph";

    protected override void HandleEvent(KeyPressInfo keyPressInfo, ITransaction transaction)
    {
        var currentParent = Context.GetParent();
        var marks = GetMarksForParagraph();
        
        // Cursor at the very start of the paragraph
        if (!Context.HasAnchor)
        {
            var previousSibling = currentParent.PreviousSibling();
            var newPreviousParagraph = transaction.NodeFactory.Paragraph(previousSibling, currentParent, marks);
            transaction.Insert(newPreviousParagraph, currentParent.Parent!);
            transaction.AddCursorPosition(CursorTarget.StartOf(currentParent.Id));
            return;
        }

        var nextSibling = currentParent.NextSibling();
        var newNextParagraph = transaction.NodeFactory.Paragraph(currentParent, nextSibling, marks);
        transaction.Insert(newNextParagraph, currentParent.Parent!);
        transaction.MoveRange(Context.RightAnchorNodeId, null, newNextParagraph, null);
        transaction.AddCursorPosition(CursorTarget.StartOf(newNextParagraph.Id));
    }
    
    private IReadOnlyDictionary<MarkKey, string> GetMarksForParagraph()
    {
        var referenceNode = Context.RightAnchorNode ?? Context.AnchorNode ?? Context.GetParent();
        return referenceNode.GetComputedMarks();
    }
}