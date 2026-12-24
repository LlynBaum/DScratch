using DScratch.E2E.Framework;
using DScratch.Interactions;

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
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(text.Length));
        }
    }

    [Test]
    public async Task WriteText_AtStartOfText_PrependsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");

        await Page.SetCursorAsync("Darki-2", 0);
        await Page.TypeAtCurrentCursorAsync(text);

        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("a");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-3"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(text.Length));
        }
    }

    [Test]
    public async Task WriteText_AtEndOfText_PrependsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");

        await Page.SetCursorAsync("Darki-2", 1);
        await Page.TypeAtCurrentCursorAsync(text);

        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("a" + text);
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(text.Length + 1));
        }
    }

    [Test]
    public async Task WriteText_InMiddleOfText_PrependsCharactersAndAdvancesCursor()
    {
        const string text = "DScratch";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("ab");

        await Page.SetCursorAsync("Darki-2", 1);
        await Page.TypeAtCurrentCursorAsync(text);

        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("b");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-4"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(text.Length));
        }
    }

    [Test]
    public async Task WriteText_ReplaceTextSelectionWithTypedText()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abcd");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 1,
            FocusId = "Darki-2",
            FocusOffset = 3
        });

        await Page.TypeAtCurrentCursorAsync("f");

        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("f");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("d");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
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
        
        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-11",
            FocusOffset = 2
        });

        await Page.TypeAtCurrentCursorAsync("x");

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("x");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("gh");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-15"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }

    // ISSUE-002: Typing after Ctrl+A across multiple paragraphs replaces the entire document
    [Test]
    public async Task WriteText_AfterCtrlAAcrossMultipleParagraphs_ReplacesEntireDocument()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First line");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Second line");

        await Page.Keyboard.PressAsync("Control+a");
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