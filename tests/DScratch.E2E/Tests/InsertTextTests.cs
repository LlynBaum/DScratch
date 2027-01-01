using DScratch.E2E.Framework;

namespace DScratch.E2E.Tests;

public class InsertTextTests : PlaywrightTestBase
{
    [Test]
    public async Task WriteText_IntoEmptyParagraph_AppendsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        
        await Page.TypeAtCurrentCursorAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync(text);
        
        await AssertCursorAtAsync(DefaultPage.Paragraph, text.Length);
    }

    [Test]
    public async Task WriteText_AtStartOfText_PrependsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");

        await SetCursorAtAsync(DefaultPage.Paragraph.TextSpan, 0);
        await Page.TypeAtCurrentCursorAsync(text);

        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("a");
        
        await AssertCursorAtAsync(DefaultPage.Paragraph, text.Length);
    }

    [Test]
    public async Task WriteText_AtEndOfText_PrependsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");

        await SetCursorAtAsync(DefaultPage.Paragraph.TextSpan, 1);
        await Page.TypeAtCurrentCursorAsync(text);

        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("a" + text);
        
        await AssertCursorAtAsync(DefaultPage.Paragraph, text.Length + 1);
    }

    [Test]
    public async Task WriteText_InMiddleOfText_PrependsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("ab");

        await SetCursorAtAsync(DefaultPage.Paragraph.TextSpan, 1);
        await Page.TypeAtCurrentCursorAsync(text);

        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("b");

        await AssertCursorAtAsync(DefaultPage.Paragraph, 1 + text.Length);
    }

    [Test]
    public async Task WriteText_ReplaceTextSelectionWithTypedText()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abcd");

        await SelectText(DefaultPage.Paragraph.TextSpan, 1, DefaultPage.Paragraph.TextSpan, 3);

        await Page.TypeAtCurrentCursorAsync("f");

        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("f");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("d");

        await AssertCursorAtAsync(DefaultPage.Paragraph, 2);
    }

    [Test]
    public async Task WriteText_ReplaceTextSelectionWithTypedText_AndMergeParagraphs()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abcd");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("wtf");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("efgh");
        
        await SelectText(DefaultPage.Paragraph.First.TextSpan, 2, DefaultPage.Paragraph.Last.TextSpan, 2);

        await Page.TypeAtCurrentCursorAsync("x");

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("x");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("gh");

        await AssertCursorAtAsync(DefaultPage.Paragraph, 3);
    }

    // ISSUE-002: Typing after Ctrl+A across multiple paragraphs replaces the entire document
    [Test]
    public async Task WriteText_AfterCtrlAAcrossMultipleParagraphs_ReplacesEntireDocument()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First line");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Second line");

        await Page.SelectAllAsync();
        await Page.TypeAtCurrentCursorAsync("New text");

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("New text");
    }

    // ISSUE-004: Clicking empty page area below text places cursor at the end of the document
    [Test]
    public async Task ClickEmptyPageBelowText_PlacesCursorAtEndOfLastParagraph()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Hello world");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hello world");

        await DefaultPage.ClickAsync(new() { Position = new() { X = 100, Y = 300 } });
        await Page.TypeAtCurrentCursorAsync("END");

        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hello worldEND");
    }
}