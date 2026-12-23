using DScratch.Interactions.UserStates;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Marks;

public class ToggleFontStyle : IMarkCommand
{
    public void Execute(ITransaction transaction, DNode anchor, NodeId? start, NodeId? end)
    {
        var value = anchor.GetComputedMarks().GetValueOrDefault(MarkKey.FontStyle);
        transaction.UpdateMark(start, end, MarkKey.FontStyle, value is "italic" ? "normal" : "italic");
    }

    public void AddPending(IUserStateService userStateService)
    {
        userStateService.CheckMark(MarkKey.FontStyle, out var value);
        userStateService.AddPendingMark(MarkKey.FontStyle, value is "italic" ? "normal" : "italic");
    }
}