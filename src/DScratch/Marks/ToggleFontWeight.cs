using DScratch.Interactions.UserStates;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Marks;

public class ToggleFontWeight : IMarkCommand
{
    public void Execute(ITransaction transaction, DNode anchor, NodeId? start, NodeId? end)
    {
        var value = anchor.GetComputedMarks().GetValueOrDefault(MarkKey.FontWeight);
        transaction.UpdateMark(start, end, MarkKey.FontWeight, value is "bold" ? "normal" : "bold");
    }
    
    public void AddPending(IUserStateService userStateService)
    {
        var value = userStateService.GetMarkValue(MarkKey.FontWeight);
        userStateService.AddPendingMark(MarkKey.FontWeight, value is "bold" ? "normal" : "bold");
    }
}