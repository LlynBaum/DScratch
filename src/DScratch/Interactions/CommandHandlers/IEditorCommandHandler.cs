using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers;

public interface IEditorCommandHandler<in TCommand> where TCommand : IEditorCommand
{
    TransactionResult Execute(CursorInfo cursorInfo, TCommand command);
}