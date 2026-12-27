using DScratch.Client.Services;
using DScratch.Interactions;
using DScratch.Transactions;

namespace DScratch.Client.Pages.Editor.Debugging;

public partial class DebugExceptions(IEditorDebugService editorDebugService) : IDisposable
{
    private int selectedIndex = -1;

    private IReadOnlyList<DebugExceptionInfo> Exceptions => editorDebugService.Exceptions;

    private int ResolvedIndex
    {
        get
        {
            if (Exceptions.Count == 0) return -1;
            if (selectedIndex < 0 || selectedIndex >= Exceptions.Count)
            {
                return Exceptions.Count - 1;
            }

            return selectedIndex;
        }
    }

    private DebugExceptionInfo? SelectedException => ResolvedIndex >= 0 ? Exceptions[ResolvedIndex] : null;

    private KeyPressInfo? SelectedKeyPressInfo => SelectedException?.KeyPressInfo;

    private TransactionException? SelectedTransactionException =>
        SelectedException is null ? null : FindTransactionException(SelectedException.Exception);

    private IReadOnlyList<StepData> AttemptedSteps =>
        SelectedTransactionException?.AttemptedSteps
            .Where(s => s is not null)
            .Select(StepsReflectionHelper.GetStepData)
            .ToList() ?? [];

    protected override void OnInitialized()
    {
        editorDebugService.ExceptionReported += OnExceptionReported;
        selectedIndex = Exceptions.Count - 1;
    }

    private void OnExceptionReported()
    {
        selectedIndex = Exceptions.Count - 1;
        InvokeAsync(StateHasChanged);
    }

    private void SelectPrevious()
    {
        if (ResolvedIndex > 0)
        {
            selectedIndex = ResolvedIndex - 1;
        }
    }

    private void SelectNext()
    {
        if (ResolvedIndex >= 0 && ResolvedIndex < Exceptions.Count - 1)
        {
            selectedIndex = ResolvedIndex + 1;
        }
    }

    private void ClearExceptions()
    {
        selectedIndex = -1;
        editorDebugService.ClearExceptions();
    }

    private static TransactionException? FindTransactionException(Exception exception)
    {
        var current = exception;
        while (current is not null)
        {
            if (current is TransactionException transactionException)
            {
                return transactionException;
            }

            current = current.InnerException;
        }

        return null;
    }

    private static IReadOnlyList<Exception> GetInnerExceptions(Exception exception)
    {
        var result = new List<Exception>();
        var current = exception.InnerException;
        while (current is not null)
        {
            result.Add(current);
            current = current.InnerException;
        }

        return result;
    }

    private static string GetStepBadgeClass(string stepName) => stepName.ToLowerInvariant() switch
    {
        "insertstep" => "insert",
        "deletestep" or "deleterangestep" => "delete",
        "moverangestep" => "move",
        "replacenodestep" => "replace",
        "updatemarkstep" => "mark",
        "updateattributestep" => "attribute",
        _ => "default"
    };

    public void Dispose()
    {
        editorDebugService.ExceptionReported -= OnExceptionReported;
    }
}
