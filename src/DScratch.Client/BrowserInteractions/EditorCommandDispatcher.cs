using DScratch.Client.Services;
using DScratch.Interactions;
using DScratch.Interactions.CommandHandlers;
using DScratch.Interactions.UserStates;
using DScratch.TreeVisualizers;

namespace DScratch.Client.BrowserInteractions;

public class EditorCommandDispatcher(
    IServiceProvider serviceProvider,
    DJsInvoker jsInvoker,
    IDScratchService dScratchService,
    IUserStateService userStateService,
    BrowserEventHelper browserEventHelper,
    IEditorDebugService editorDebugService,
    ILogger<EditorCommandDispatcher> logger) : IEditorCommandDispatcher
{
    public async Task DispatchAsync<TCommand>(TCommand command) where TCommand : IEditorCommand
    {
        var selectionInfo = await jsInvoker.GetEditorSelectionAsync();
        if (selectionInfo is null || selectionInfo.AnchorNodeId.IsRoot || selectionInfo.FocusNodeId.IsRoot)
        {
            return;
        }
        
        var handler = serviceProvider.GetService<IEditorCommandHandler<TCommand>>();
        if (handler is null)
        {
            logger.LogError("No handler registered for command: {Command}", command.GetType().Name);
            return;
        }
        
        try
        {
            var result = handler.Execute(selectionInfo, command);
            var postTransactionState = await jsInvoker.ApplyTransaction(result);
            browserEventHelper.OnSelectionChange(postTransactionState.CursorInfo);

            editorDebugService.NotifySelectionChange(selectionInfo);
            editorDebugService.NotifyDocumentChanged(new DebugTransactionInfo(result, new KeyPressInfo
            {
                InputType = command.GetType().Name,
                Data = null,
                CursorInfo = selectionInfo
            }));

            if (editorDebugService.IsDebugEnabled)
            {
                var visualizer = new DocumentVisualizer(dScratchService.Document);
                visualizer.Print();
            }
        }
        catch (Exception e)
        {
            logger.LogError(e, "Failed to dispatch Command of type {CommandName}.", typeof(TCommand).Name);
            editorDebugService.ReportException(e, new KeyPressInfo
            {
                InputType = "Command",
                Data = null,
                CursorInfo = selectionInfo
            });
        }
    }
}