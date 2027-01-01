using DScratch.E2E.Framework;

namespace DScratch.E2E.Tests.Paging;

public class PageOverflowTest : PlaywrightTestBase
{
    protected override bool EnableTracing => true;

    [Test]
    public async Task CreatesNewPage_WhenBlockOverflows_AndNextPageDoesNotExistYet()
    {
        await DefaultPage.ClickAsync();

        for (var i = 0; i < 28; i++)
        {
            await Page.EnterAsync();
            await Expect(Editor.EditorPage).ToHaveCountAsync(1);
            await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(i + 2);
        }

        await Page.EnterAsync();
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph).ToHaveCountAsync(29);
        await Expect(Editor.EditorPage.Nth(1).Paragraph).ToHaveCountAsync(1);
        
        await AssertCursorAtAsync(Editor.EditorPage.Nth(1).Paragraph, 0);
    }
    
    [Test]
    public async Task MovesToNextPage_WhenBlockOverflows_AndNextPageExists()
    {
        await DefaultPage.ClickAsync();

        for (var i = 0; i < 29; i++)
        {
            await Page.EnterAsync();
        }

        await Page.ArrowUpAsync();
        await Page.ArrowUpAsync();
        await Page.EnterAsync();
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph).ToHaveCountAsync(29);
        await Expect(Editor.EditorPage.Nth(1).Paragraph).ToHaveCountAsync(2);
    }
    
    [Test]
    public async Task CreatesNewPage_WhenTextOverflows_AndNextPageDoesNotExistYet()
    {
        const string overflowText = "jlökgfjslkfjasölkj dfölkaj sdlkfj aölksdj flök ajsdfölkj jlökgfjslkfjasölkj dfölkaj sdlkfj aölksdj flök ajsdfölkj aölskdfj ölaksjdfölk jasöldkfj aölksjdf ölkajsödlfk jasölkdj fölkasj dfölkaj slök fjlköasdj flkasj dlfkjasölkdfj ölkasdjf lökasjdlökfjaslökd fjlökas jflkj öjlöj";

        await DefaultPage.ClickAsync();

        for (var i = 0; i < 28; i++)
        {
            await Page.EnterAsync();
            await Expect(Editor.EditorPage).ToHaveCountAsync(1);
            await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(i + 2);
        }
        await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(29);

        await Page.TypeAtCurrentCursorAsync(overflowText);
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph.Last).ToHaveAttributeAsync("data-split-part", "1");
        await Expect(Editor.EditorPage.Nth(1).Paragraph).ToHaveAttributeAsync("data-split-part", "2");
        
        var page2Paragraph = Editor.EditorPage.Nth(1).Paragraph;
        var page2Text = await page2Paragraph.TextContentAsync();
        await AssertCursorAtAsync(page2Paragraph, page2Text!.Length);
    }
    
    [Test]
    public async Task MergesTextBackOnNextPage_WhenTextWasOverflows_AndIsMovedToSamePageAgain_WhileTyping()
    {
        const string overflowText = "jlökgfjslkfjasölkj dfölkaj sdlkfj aölksdj flök ajsdfölkj jlökgfjslkfjasölkj dfölkaj sdlkfj aölksdj flök ajsdfölkj aölskdfj ölaksjdfölk jasöldkfj aölksjdf ölkajsödlfk jasölkdj fölkasj dfölkaj slök fjlköasdj flkasj dlfkjasölkdfj ölkasdjf lökasjdlökfjaslökd fjlökas jflkj öjlöj";

        await DefaultPage.ClickAsync();

        for (var i = 0; i < 28; i++)
        {
            await Page.EnterAsync();
            await Expect(Editor.EditorPage).ToHaveCountAsync(1);
            await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(i + 2);
        }

        await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(29);
        await Page.TypeAtCurrentCursorAsync(overflowText);
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph.Last).ToHaveAttributeAsync("data-split-part", "1");
        await Expect(Editor.EditorPage.Nth(1).Paragraph).ToHaveAttributeAsync("data-split-part", "2");

        await SetCursorAtAsync(Editor.EditorPage.Nth(0).Paragraph.Last.TextSpan, 0);
        await Page.TypeAtCurrentCursorAsync("abc");
        
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph.Last).ToHaveAttributeAsync("data-split-part", "1");
        await Expect(Editor.EditorPage.Nth(1).Paragraph).ToHaveAttributeAsync("data-split-part", "2");
        await Expect(Editor.EditorPage.Nth(1).TextSpan).ToHaveCountAsync(1);
    }
    
    [Test]
    public async Task MergesTextBackOnNextPage_WhenTextWasOverflows_AndIsMovedToSamePageAgain_WhenCreatingNewParagraph()
    {
        const string overflowText = "jlökgfjslkfjasölkj dfölkaj sdlkfj aölksdj flök ajsdfölkj jlökgfjslkfjasölkj dfölkaj sdlkfj aölksdj flök ajsdfölkj aölskdfj ölaksjdfölk jasöldkfj aölksjdf ölkajsödlfk jasölkdj fölkasj dfölkaj slök fjlköasdj flkasj dlfkjasölkdfj ölkasdjf lökasjdlökfjaslökd fjlökas jflkj öjlöj";

        await DefaultPage.ClickAsync();

        for (var i = 0; i < 28; i++)
        {
            await Page.EnterAsync();
            await Expect(Editor.EditorPage).ToHaveCountAsync(1);
            await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(i + 2);
        }

        await Expect(Editor.EditorPage.Paragraph).ToHaveCountAsync(29);
        await Page.TypeAtCurrentCursorAsync(overflowText);
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph.Last).ToHaveAttributeAsync("data-split-part", "1");
        await Expect(Editor.EditorPage.Nth(1).Paragraph).ToHaveAttributeAsync("data-split-part", "2");
        
        await SetCursorAtAsync(Editor.EditorPage.Nth(0).Paragraph.First, 0);
        await Page.EnterAsync();
        
        await Expect(Editor.EditorPage).ToHaveCountAsync(2);
        await Expect(Editor.EditorPage.Nth(0).Paragraph.Last).Not.ToHaveAttributeAsync("data-split-part", "1");
        await Expect(Editor.EditorPage.Nth(0).TextSpan).ToHaveCountAsync(0);
        await Expect(Editor.EditorPage.Nth(1).Paragraph).Not.ToHaveAttributeAsync("data-split-part", "2");
        await Expect(Editor.EditorPage.Nth(1).TextSpan).ToHaveCountAsync(1);
        await Expect(Editor.EditorPage.Nth(1).TextSpan).ToHaveTextAsync(overflowText);
    }
}