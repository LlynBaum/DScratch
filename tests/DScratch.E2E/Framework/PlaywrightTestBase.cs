using DScratch.Interactions;
using Microsoft.Playwright;

namespace DScratch.E2E.Framework;

public class PlaywrightTestBase : E2ETestsRunnerBase
{
    protected ILocator Editor => Page.Locator("#doc-editor");
    
    protected ILocator DefaultPage => Editor.EditorPage.Nth(0).Locator("div[contenteditable]");

    protected EditorMenuLocator EditorMenu => new EditorMenuLocator(Page.Locator("nav.menu"));
    
    [SetUp]
    public async Task NavigateToEditor()
    {
        // Wait for the Blazor WASM engine to fully load and hydrate the editor
        await DefaultPage.WaitForAsync(new() { State = WaitForSelectorState.Visible });
    }
    
    protected async Task AssertCursorAtAsync(ILocator locator, int offset, string assertCharacter = "$")
    {
        var text = await locator.TextContentAsync() ?? string.Empty;
        var expectedText = text.Insert(offset, assertCharacter);
        await Page.TypeAtCurrentCursorAsync(assertCharacter);
        await Expect(locator).ToHaveTextAsync(expectedText);
    }
    
    protected async Task AssertSelectedTextAsync(string expected)
    {
        var selected = await Page.EvaluateAsync<string>("() => window.getSelection()?.toString() ?? ''");
        Assert.That(selected, Is.EqualTo(expected));
    }

    protected async Task SetCursorAtAsync(ILocator start, int startOffset)
    {
        var startId = await start.GetAttributeAsync("data-dnode-id");
        await SetSelectionAsync(new CursorInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = startId!,
            AnchorOffset = startOffset,
            FocusId = startId!,
            FocusOffset = startOffset,
        });
    }
    
    protected async Task SelectText(ILocator start, int startOffset, ILocator end, int endOffset, SelectionDirection direction = SelectionDirection.Forward)
    {
        var startId = await start.GetAttributeAsync("data-dnode-id");
        var endId = await end.GetAttributeAsync("data-dnode-id");
        await SetSelectionAsync(new CursorInfo
        {
            Direction = direction,
            AnchorId = startId!,
            AnchorOffset = startOffset,
            FocusId = endId!,
            FocusOffset = endOffset,
        });
    }
    
    private async Task SetSelectionAsync(CursorInfo cursorInfo)
    {
        var payload = new object?[] 
        { 
            cursorInfo.Direction.ToString().ToLowerInvariant(),
            cursorInfo.AnchorId, 
            cursorInfo.AnchorOffset, 
            cursorInfo.FocusId, 
            cursorInfo.FocusOffset 
        };

        await Page.EvaluateAsync("""
                                 (args) => {
                                     const [direction, anchorId, anchorOffset, focusId, focusOffset] = args;
                                     window.__dscratch_test__?.setSelection({
                                         direction: direction,
                                         anchorId: anchorId,
                                         anchorOffset: anchorOffset,
                                         focusId: focusId,
                                         focusOffset: focusOffset
                                     });
                                 }
                                 """, payload);
    }
}