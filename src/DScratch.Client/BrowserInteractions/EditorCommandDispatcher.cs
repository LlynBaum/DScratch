using DScratch.Client.Services;
using DScratch.Interactions;
using DScratch.Interactions.CommandHandlers;
using DScratch.TreeVisualizers;

namespace DScratch.Client.BrowserInteractions;

public class EditorCommandDispatcher(
    IServiceProvider serviceProvider,
    DJsInvoker jsInvoker,
    IDScratchService dScratchService,
    BrowserEventHelper browserEventHelper,
    IEditorDebugService editorDebugService,
    ILogger<EditorCommandDispatcher> logger) : IEditorCommandDispatcher
{
    public async Task DispatchAsync<TCommand>(TCommand command) where TCommand : IEditorCommand
    {
        var cursorInfo = await jsInvoker.GetEditorSelectionAsync();
        if (cursorInfo is null || cursorInfo.AnchorNodeId.IsRoot || cursorInfo.FocusNodeId.IsRoot)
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
            // make sure that the UserState has the same cursorInfo, even if the debounce time of 100ms from JS did not trigger yet
            browserEventHelper.OnSelectionChange(cursorInfo);
            var result = handler.Execute(cursorInfo, command);
            var postTransactionState = await jsInvoker.ApplyTransaction(result);
            browserEventHelper.OnSelectionChange(postTransactionState.CursorInfo);

            editorDebugService.NotifySelectionChange(cursorInfo);
            editorDebugService.NotifyDocumentChanged(new DebugTransactionInfo(result, new KeyPressInfo
            {
                InputType = command.GetType().Name,
                Data = null,
                CursorInfo = cursorInfo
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
                CursorInfo = cursorInfo
            });
        }
    }
}