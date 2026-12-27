using DScratch.Interactions;

namespace DScratch.Client.Services;

public class EditorDebugFake : IEditorDebugService
{
    public IReadOnlyList<DebugTransactionInfo> Transactions { get; } = [];
    public IReadOnlyList<DebugExceptionInfo> Exceptions { get; } = [];
    public SelectionInfo? CurrentClientSelection => null;

    public bool IsDebugEnabled
    {
        get => false;
        set
        {
            _ = value;
            DebugModeChanged?.Invoke();
        }
    }

    public event Action? DocumentChanged;
    public event Action? SelectionChanged;
    public event Action? DebugModeChanged;
    public event Action? ExceptionReported;

    public void NotifyDocumentChanged(DebugTransactionInfo debugTransactionResult)
    {
        DocumentChanged?.Invoke();
    }

    public void NotifySelectionChange(SelectionInfo? selectionInfo) 
    { 
        SelectionChanged?.Invoke();
    }

    public void ReportException(Exception e, KeyPressInfo? receivedKeyPressInfo)
    {
        ExceptionReported?.Invoke();
    }

    public void ClearExceptions()
    {
        ExceptionReported?.Invoke();
    }
}