using DScratch.E2E.Framework;

namespace DScratch.E2E.Tests.Links;

public class AddLinkTest : PlaywrightTestBase
{
    [Test]
    public async Task AddLink_SelectionDirectionNone_AddsLinkWithDisplayText()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");

        await EditorMenu.ClickAddLink();

        await Expect(Page.Locator("#add-link-popover")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover .display-text")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover .link-url")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover button")).ToBeDisabledAsync();

        await Page.Locator("#add-link-popover .display-text").FillAsync("test");
        await Expect(Page.Locator("#add-link-popover button")).ToBeDisabledAsync();
        await Page.Locator("#add-link-popover .link-url").FillAsync("dscratch.darki.dev");
        await Expect(Page.Locator("#add-link-popover button")).Not.ToBeDisabledAsync();
        await Expect(Page.Locator("#add-link-popover input.link-target")).Not.ToBeCheckedAsync();

        await Page.Locator("#add-link-popover button").ClickAsync();
        await Expect(Page.Locator("#add-link-popover")).Not.ToBeVisibleAsync();

        await Expect(DefaultPage.Paragraph).ToContainTextAsync("abctest");
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("abc");
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("href", "dscratch.darki.dev");
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("target", "_self");
        await Expect(DefaultPage.Paragraph.Link).ToHaveTextAsync("test");

        await AssertCursorAtAsync(DefaultPage.Paragraph, 7);
    }
    
    [Test]
    public async Task AddLink_WithSelection_AddsLink()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");

        await SelectText(DefaultPage.Paragraph.TextSpan, 1, DefaultPage.Paragraph.TextSpan, 3);
        
        await EditorMenu.ClickAddLink();

        await Expect(Page.Locator("#add-link-popover")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover .display-text")).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover .link-url")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover button")).ToBeDisabledAsync();

        await Page.Locator("#add-link-popover .link-url").FillAsync("dscratch.darki.dev");
        await Expect(Page.Locator("#add-link-popover button")).Not.ToBeDisabledAsync();

        await Page.Locator("#add-link-popover button").ClickAsync();
        await Expect(Page.Locator("#add-link-popover")).Not.ToBeVisibleAsync();

        await Expect(DefaultPage.Paragraph.AllChildren).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph).ToContainTextAsync("abc");
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("href", "dscratch.darki.dev");
        await Expect(DefaultPage.Paragraph.Link).ToHaveTextAsync("bc");
        
        await AssertCursorAtAsync(DefaultPage.Paragraph, 3);
    }
    
    [Test]
    public async Task AddLink_WithSelectionMultiline_AddsLink()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("def");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("ghi");

        await SelectText(DefaultPage.Paragraph.Nth(0).TextSpan, 1, DefaultPage.Paragraph.Nth(2).TextSpan, 1);
        
        await EditorMenu.ClickAddLink();

        await Expect(Page.Locator("#add-link-popover")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover .display-text")).Not.ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover .link-url")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover button")).ToBeDisabledAsync();

        await Page.Locator("#add-link-popover .link-url").FillAsync("dscratch.darki.dev");
        await Expect(Page.Locator("#add-link-popover button")).Not.ToBeDisabledAsync();

        await Page.Locator("#add-link-popover button").ClickAsync();
        await Expect(Page.Locator("#add-link-popover")).Not.ToBeVisibleAsync();

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(3);
        await Expect(DefaultPage.Paragraph.Nth(0)).ToContainTextAsync("abc");
        await Expect(DefaultPage.Paragraph.Nth(1)).ToContainTextAsync("def");
        await Expect(DefaultPage.Paragraph.Nth(2)).ToContainTextAsync("ghi");

        await Expect(DefaultPage.Paragraph.Nth(0).AllChildren).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.Nth(0).TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.Nth(0).Link).ToHaveAttributeAsync("href", "dscratch.darki.dev");
        await Expect(DefaultPage.Paragraph.Nth(0).Link).ToHaveTextAsync("bc");
        
        await Expect(DefaultPage.Paragraph.Nth(1).AllChildren).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.Nth(1).Link).ToHaveAttributeAsync("href", "dscratch.darki.dev");
        await Expect(DefaultPage.Paragraph.Nth(1).Link).ToHaveTextAsync("def");
        
        await Expect(DefaultPage.Paragraph.Nth(2).AllChildren).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.Nth(2).Link).ToHaveAttributeAsync("href", "dscratch.darki.dev");
        await Expect(DefaultPage.Paragraph.Nth(2).Link).ToHaveTextAsync("g");
        await Expect(DefaultPage.Paragraph.Nth(2).TextSpan.Last).ToHaveTextAsync("hi");
        
        await AssertCursorAtAsync(DefaultPage.Paragraph.Nth(2), 1);
    }
    
    [Test]
    public async Task AddLinkWithTargetNewTab_AddsLinkWithTargetBlank()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");

        await EditorMenu.ClickAddLink();

        await Expect(Page.Locator("#add-link-popover")).ToBeVisibleAsync();
        await Expect(Page.Locator("#add-link-popover input.link-target")).ToBeVisibleAsync();

        await Page.Locator("#add-link-popover .display-text").FillAsync("test");
        await Page.Locator("#add-link-popover .link-url").FillAsync("dscratch.darki.dev");
        await Page.Locator("#add-link-popover input.link-target").CheckAsync();
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("target", "_blank");
    }

    // ISSUE-013: Wrapping selected text at the end of a paragraph with Add Link works without crashing
    [Test]
    public async Task AddLink_WithBackwardSelectionAtEndOfParagraph_AddsLink()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Hello Click");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hello Click");

        for (var i = 0; i < 5; i++)
        {
            await Page.ArrowLeftAsync(shift: true);
        }

        await EditorMenu.ClickAddLink();
        await Expect(Page.Locator("#add-link-popover")).ToBeVisibleAsync();

        await Page.Locator("#add-link-popover .link-url").FillAsync("https://end.dev");
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(Page.Locator("#add-link-popover")).Not.ToBeVisibleAsync();
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("Hello ");
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("href", "https://end.dev");
        await Expect(DefaultPage.Paragraph.Link).ToHaveTextAsync("Click");
    }

    // ISSUE-013: Wrapping a backward multi-paragraph selection with Add Link works without crashing
    [Test]
    public async Task AddLink_WithBackwardMultilineSelection_AddsLink()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First line");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Second line");

        await Page.ArrowLeftAsync();
        await Page.ArrowLeftAsync();
        await Page.ArrowUpAsync(shift: true);

        await EditorMenu.ClickAddLink();
        await Expect(Page.Locator("#add-link-popover")).ToBeVisibleAsync();

        await Page.Locator("#add-link-popover .link-url").FillAsync("https://multi.dev");
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(Page.Locator("#add-link-popover")).Not.ToBeVisibleAsync();
        await Expect(DefaultPage.Paragraph.Last.Link).ToHaveAttributeAsync("href", "https://multi.dev");
        await Expect(DefaultPage.Paragraph.Last.Link).ToHaveTextAsync("Second li");
    }
}