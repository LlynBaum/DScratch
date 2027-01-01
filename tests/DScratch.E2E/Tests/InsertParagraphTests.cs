using DScratch.E2E.Framework;

namespace DScratch.E2E.Tests;

public class InsertParagraphTests : PlaywrightTestBase
{
    [Test]
    public async Task InsertParagraph_CreatesNewParagraph_AfterEmptyParagraph()
    {
        await DefaultPage.ClickAsync();

        await Page.EnterAsync();
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        
        await AssertCursorAtAsync(DefaultPage.Paragraph.Last, 0);
    }

    [Test]
    public async Task InsertParagraph_AtEndOfParagraph_CreatesNewParagraphAfterCurrent()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("a");
        await SetCursorAtAsync(DefaultPage.Paragraph.TextSpan, 1);

        await Page.EnterAsync();
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.First.TextSpan).ToHaveTextAsync("a");
        
        await AssertCursorAtAsync(DefaultPage.Paragraph.Last, 0);
    }
    
    [Test]
    public async Task InsertParagraph_AtStartOfParagraph_CreatesNewParagraphBeforeCurrent()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("a");
        await SetCursorAtAsync(DefaultPage.Paragraph.TextSpan, 0);

        await Page.EnterAsync();
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.Last.TextSpan).ToHaveTextAsync("a");
        
        await AssertCursorAtAsync(DefaultPage.Paragraph.Last, 0);
    }

    [Test]
    public async Task InsertParagraph_InMiddleOfParagraph_SplitsTextIntoTwo()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("ab");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("ab");
        await SetCursorAtAsync(DefaultPage.Paragraph.TextSpan, 1);

        await Page.EnterAsync();
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.First.TextSpan).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.Last.TextSpan).ToHaveTextAsync("b");
        
        await AssertCursorAtAsync(DefaultPage.Paragraph.Last, 0);
    }
    
    [Test]
    public async Task InsertParagraph_DeleteSelection_AndCreatesParagraph()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abcd");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("wtf");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("efgh");
        
        await SelectText(DefaultPage.Paragraph.First.TextSpan, 2, DefaultPage.Paragraph.Last.TextSpan, 2);

        await Page.EnterAsync();

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.First.TextSpan.First).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.Last.TextSpan.Last).ToHaveTextAsync("gh");

        await AssertCursorAtAsync(DefaultPage.Paragraph.Last, 0);
    }
}