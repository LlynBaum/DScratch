using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers;

public abstract class CommandBase<TCommand>(IDScratchService dScratchService) : IEditorCommandHandler<TCommand> where TCommand : IEditorCommand
{
    public TransactionResult Execute(CursorInfo cursorInfo, TCommand command)
    {
        var transaction = dScratchService.StartTransaction();
        Handle(transaction, cursorInfo, command);
        return dScratchService.Apply(transaction);
    }

    protected abstract void Handle(ITransaction transaction, CursorInfo cursorInfo, TCommand command);
}