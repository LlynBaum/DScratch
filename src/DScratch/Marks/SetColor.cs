using DScratch.Interactions.UserStates;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Marks;

public class SetColor(string color) : IMarkCommand
{
    public void Execute(ITransaction transaction, DNode anchor, NodeId? start, NodeId? end)
    {
        transaction.UpdateMark(start, end, MarkKey.Color, color);
    }

    public void AddPending(IUserStateService userStateService)
    {
        userStateService.AddPendingMark(MarkKey.Color, color);
    }
}