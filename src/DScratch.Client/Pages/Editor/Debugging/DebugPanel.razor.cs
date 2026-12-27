using DScratch.Client.Services;
using Microsoft.AspNetCore.Components;

namespace DScratch.Client.Pages.Editor.Debugging;

public partial class DebugPanel(IEditorDebugService debugService) : IDisposable
{
    [Parameter]
    public bool IsOpen { get; set; }

    private string currentTab = nameof(DebugTreePanel);

    private int ExceptionCount => debugService.Exceptions.Count;

    private bool IsConsoleLogEnabled
    {
        get => debugService.IsDebugEnabled;
        set => debugService.IsDebugEnabled = value;
    }

    protected override void OnInitialized()
    {
        debugService.ExceptionReported += OnExceptionReported;
    }

    private void OnExceptionReported()
    {
        InvokeAsync(StateHasChanged);
    }
    
    private void TogglePanel()
    {
        IsOpen = !IsOpen;
    }

    private void SwitchTab(string tab) => currentTab = tab;

    public void Dispose()
    {
        debugService.ExceptionReported -= OnExceptionReported;
    }
}