using DScratch.E2E.Framework;
using DScratch.Interactions;

namespace DScratch.E2E.Tests.Links;

public class EditLinkTest : PlaywrightTestBase
{
    [Test]
    public async Task RemoveLink_RemovesLinkFromCurrentCursorPosition()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");
        
        await Expect(Page.Locator("#link-settings-popover")).Not.ToBeVisibleAsync();
         
        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("test");
        await Page.Locator("#add-link-popover .link-url").FillAsync("dscratch.darki.dev");
        await Page.Locator("#add-link-popover button").ClickAsync();
        
        await Expect(Page.Locator("#link-settings-popover")).ToBeVisibleAsync();
        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Backward,
            AnchorId = "Darki-6",
            AnchorOffset = 4,
            FocusId = "Darki-6",
            FocusOffset = 2
        });
        await Expect(Page.Locator("#link-settings-popover")).Not.ToBeVisibleAsync();
        
        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = "Darki-6",
            AnchorOffset = 3,
            FocusId = "Darki-6",
            FocusOffset = 3
        });
        
        await Expect(DefaultPage.Paragraph.Link.TextSpan).ToHaveTextAsync("test");
        await Expect(Page.Locator("#link-settings-popover")).ToBeVisibleAsync();
        await Page.Locator("#link-settings-popover").Locator("button.remove-link").ClickAsync();
        
        await Expect(DefaultPage.Paragraph).ToContainTextAsync("abctest");
        await Expect(DefaultPage.Paragraph.Link).ToHaveCountAsync(0);
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(3));
        }
    }
    
    [Test]
    public async Task UpdateHrefOnLink_ChangesHrefOnLinkElementInDocument()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");
        
        await Expect(Page.Locator("#link-settings-popover")).Not.ToBeVisibleAsync();
         
        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("test");
        await Page.Locator("#add-link-popover .link-url").FillAsync("https://dscratch.darki.dev");
        await Page.Locator("#add-link-popover button").ClickAsync();
        
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("href", "https://dscratch.darki.dev");
        
        await Expect(Page.Locator("#link-settings-popover")).ToBeVisibleAsync();
        await Expect(Page.Locator("#link-settings-popover").Locator("input.link-url")).ToHaveValueAsync("https://dscratch.darki.dev/");
        await Page.Locator("#link-settings-popover").Locator("input.link-url").ClearAsync();
        await Page.Locator("#link-settings-popover").Locator("input.link-url").FillAsync("https://www.google.com");
        await DefaultPage.ClickAsync();
        
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("href", "https://www.google.com");
    }
    
    [Test]
    public async Task UpdateTargetOnLink_ChangesTargetOnLinkElementInDocument()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");
        
        await Expect(Page.Locator("#link-settings-popover")).Not.ToBeVisibleAsync();
         
        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("test");
        await Page.Locator("#add-link-popover .link-url").FillAsync("https://dscratch.darki.dev");
        await Page.Locator("#add-link-popover button").ClickAsync();
        
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("target", "_self");
        
        await Expect(Page.Locator("#link-settings-popover")).ToBeVisibleAsync();
        await Expect(Page.Locator("#link-settings-popover").Locator("input.edit-link-target")).Not.ToBeCheckedAsync();
        await Page.Locator("#link-settings-popover").Locator("input.edit-link-target").CheckAsync();
        await Expect(Page.Locator("#link-settings-popover").Locator("input.edit-link-target")).ToBeCheckedAsync();
        
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("target", "_blank");
    }

    // ISSUE-012: Pressing Enter at the end of a link creates a new paragraph without throwing
    [Test]
    public async Task InsertParagraph_AtEndOfLink_CreatesNewParagraph()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Visit ");

        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("Example");
        await Page.Locator("#add-link-popover .link-url").FillAsync("https://example.com");
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(DefaultPage.Paragraph.Link.TextSpan).ToHaveTextAsync("Example");

        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Next line");

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.First).ToHaveTextAsync("Visit Example");
        await Expect(DefaultPage.Paragraph.Last).ToHaveTextAsync("Next line");
        await Expect(DefaultPage.Paragraph.Last.Link).ToHaveCountAsync(0);
    }

    // ISSUE-012: Pressing Enter in the middle of a link splits into two paragraphs without throwing
    [Test]
    public async Task InsertParagraph_InMiddleOfLink_SplitsParagraph()
    {
        await DefaultPage.ClickAsync();

        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("Example");
        await Page.Locator("#add-link-popover .link-url").FillAsync("https://example.com");
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(DefaultPage.Paragraph.Link.TextSpan).ToHaveTextAsync("Example");

        for (var i = 0; i < 4; i++)
        {
            await Page.Keyboard.PressAsync("ArrowLeft");
        }

        await Page.EnterAsync();

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.First).ToHaveTextAsync("Exa");
        await Expect(DefaultPage.Paragraph.Last).ToHaveTextAsync("mple");
    }

    // ISSUE-014: Clicking Remove Link after editing the URL in LinkSettingsPopover still removes the link
    [Test]
    public async Task RemoveLink_AfterEditingUrlInPopover_RemovesLink()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");

        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("test");
        await Page.Locator("#add-link-popover .link-url").FillAsync("https://dscratch.darki.dev");
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(Page.Locator("#link-settings-popover")).ToBeVisibleAsync();
        var urlInput = Page.Locator("#link-settings-popover").Locator("input.link-url");
        await urlInput.FillAsync("https://updated.example.com");
        await Page.Keyboard.PressAsync("Tab");
        await Expect(DefaultPage.Paragraph.Link).ToHaveAttributeAsync("href", "https://updated.example.com");

        await Page.Locator("#link-settings-popover").Locator("button.remove-link").ClickAsync();

        await Expect(Page.Locator("#link-settings-popover")).Not.ToBeVisibleAsync();
        await Expect(DefaultPage.Paragraph.Link).ToHaveCountAsync(0);
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("abctest");
    }

    // ISSUE-014: Deleting all characters inside a link removes the empty <a> element and hides the popover
    [Test]
    public async Task DeleteBackward_DeletingAllCharactersOfLink_RemovesEmptyLinkElement()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Hello ");

        await EditorMenu.ClickAddLink();
        await Page.Locator("#add-link-popover .display-text").FillAsync("Hi");
        await Page.Locator("#add-link-popover .link-url").FillAsync("https://example.com");
        await Page.Locator("#add-link-popover button").ClickAsync();

        await Expect(DefaultPage.Paragraph.Link.TextSpan).ToHaveTextAsync("Hi");

        await Page.BackspaceAsync();
        await Page.BackspaceAsync();

        await Expect(DefaultPage.Paragraph.Link).ToHaveCountAsync(0);
        await Expect(Page.Locator("#link-settings-popover")).Not.ToBeVisibleAsync();
    }
}