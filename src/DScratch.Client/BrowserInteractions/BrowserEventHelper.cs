using DScratch.Client.Services;
using DScratch.Interactions;
using DScratch.Interactions.EventHandlers;
using DScratch.Interactions.UserStates;
using Microsoft.JSInterop;

namespace DScratch.Client.BrowserInteractions;

public class BrowserEventHelper(
    DJsInvoker jsInvoker, 
    IDScratchService dScratchService,
    IUserStateService userStateService,
    IEditorDebugService editorDebugService,
    IServiceProvider serviceProvider, 
    ILogger<BrowserEventHelper> logger)
{
    [JSInvokable]
    public async Task OnKeyPressCallbackAsync(KeyPressInfo keyPressInfo)
    {
        if (keyPressInfo.CursorInfo is null || keyPressInfo.CursorInfo.AnchorNodeId.IsRoot || keyPressInfo.CursorInfo.FocusNodeId.IsRoot)
        {
            return;
        }
        
        var handler = serviceProvider.GetKeyedService<IEditorEventHandler>(keyPressInfo.InputType);
        if (handler is null) return;

        try
        {
            var result = handler.Handle(keyPressInfo);
            if (result.IsEmpty)
            {
                return;
            }
            
            var postTransactionState = await jsInvoker.ApplyTransaction(result);
            OnSelectionChange(postTransactionState.CursorInfo);
            
            editorDebugService.NotifyDocumentChanged(new DebugTransactionInfo(result, keyPressInfo));
            if (editorDebugService.IsDebugEnabled)
            {
                var visualizer = new TreeVisualizers.DocumentVisualizer(dScratchService.Document);
                visualizer.Print();
            }
        }
        catch (Exception e)
        {
            logger.LogError("Transaction failed: {Message}", e.Message);
            editorDebugService.ReportException(e, keyPressInfo);
        }
    }

    [JSInvokable]
    public void OnSelectionChange(CursorInfo? selectionInfo)
    {
        if (selectionInfo is null)
        {
            userStateService.UpdateState(null);
            editorDebugService.NotifySelectionChange(null);
            return;
        }
        
        var node = dScratchService.Document.FindNodeOrDefault(selectionInfo.AnchorNodeId);
        userStateService.UpdateState(node);

        editorDebugService.NotifySelectionChange(selectionInfo);
    }
}