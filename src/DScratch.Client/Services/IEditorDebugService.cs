using DScratch.Interactions;
using DScratch.Transactions;

namespace DScratch.Client.Services;

public record DebugTransactionInfo(TransactionResult Result, KeyPressInfo KeyPressInfo);

public record DebugExceptionInfo(Exception Exception, KeyPressInfo? KeyPressInfo, DateTime Timestamp);

public interface IEditorDebugService
{
    IReadOnlyList<DebugTransactionInfo> Transactions { get; }

    IReadOnlyList<DebugExceptionInfo> Exceptions { get; }
    
    SelectionInfo? CurrentClientSelection { get; }
    
    bool IsDebugEnabled { get; set; }
    
    event Action? DocumentChanged;
    event Action? SelectionChanged;
    event Action? DebugModeChanged;
    event Action? ExceptionReported;

    void NotifyDocumentChanged(DebugTransactionInfo debugTransactionResult);

    void NotifySelectionChange(SelectionInfo? selectionInfo);

    void ReportException(Exception e, KeyPressInfo? receivedKeyPressInfo);

    void ClearExceptions();
}