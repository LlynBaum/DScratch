using DScratch.E2E.Framework;
using DScratch.Interactions;

namespace DScratch.E2E.Tests;

public class SwitchBlockTypeTests : PlaywrightTestBase
{
    [Test]
    [TestCase(HeadingLevel.Level1)]
    [TestCase(HeadingLevel.Level2)]
    [TestCase(HeadingLevel.Level3)]
    [TestCase(HeadingLevel.Level4)]
    [TestCase(HeadingLevel.Level5)]
    [TestCase(HeadingLevel.Level6)]
    public async Task HeadingButtons_SwitchesCurrentBlockToExpectedHeading(HeadingLevel level)
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");

        await EditorMenu.ClickHeading(level);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(0);
        await Expect(DefaultPage.Heading(level)).ToHaveCountAsync(1);
        await Expect(DefaultPage.Heading(level)).ToHaveTextAsync("a");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task ParagraphButtons_SwitchesCurrentBlockToParagraph()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("a");

        await EditorMenu.ClickHeading(HeadingLevel.Level1);
        await EditorMenu.ClickParagraph();

        await Expect(DefaultPage.Heading(HeadingLevel.Level1)).ToHaveCountAsync(0);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("a");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    [TestCase(HeadingLevel.Level1)]
    [TestCase(HeadingLevel.Level2)]
    [TestCase(HeadingLevel.Level3)]
    [TestCase(HeadingLevel.Level4)]
    [TestCase(HeadingLevel.Level5)]
    [TestCase(HeadingLevel.Level6)]
    public async Task HeadingButtons_SwitchesCurrentBlockToExpectedHeading_WithSelection(HeadingLevel level)
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("ab");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("cd");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("ef");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 1,
            FocusId = "Darki-8",
            FocusOffset = 1
        });

        await EditorMenu.ClickHeading(level);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(0);
        await Expect(DefaultPage.Heading(level)).ToHaveCountAsync(3);
        await Expect(DefaultPage.Heading(level).Nth(0)).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Heading(level).Nth(1)).ToHaveTextAsync("cd");
        await Expect(DefaultPage.Heading(level).Nth(2)).ToHaveTextAsync("ef");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));

            Assert.That(selection.FocusId, Is.EqualTo("Darki-8"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task ParagraphButtons_SwitchesCurrentBlockToParagraph_WithSelection()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("ab");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("cd");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("ef");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 1,
            FocusId = "Darki-8",
            FocusOffset = 1
        });

        await EditorMenu.ClickHeading(HeadingLevel.Level1);
        await EditorMenu.ClickParagraph();

        await Expect(DefaultPage.Heading(HeadingLevel.Level1)).ToHaveCountAsync(0);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(3);
        await Expect(DefaultPage.Paragraph.Nth(0).TextSpan).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.Nth(1).TextSpan).ToHaveTextAsync("cd");
        await Expect(DefaultPage.Paragraph.Nth(2).TextSpan).ToHaveTextAsync("ef");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-8"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }

    // ISSUE-011: Switching an initial empty paragraph to a heading works without crashing
    [Test]
    public async Task HeadingButtons_InInitialEmptyParagraph_SwitchesBlockToHeading()
    {
        await DefaultPage.ClickAsync();
        await EditorMenu.ClickHeading(HeadingLevel.Level1);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(0);
        await Expect(DefaultPage.Heading1).ToHaveCountAsync(1);

        await Page.TypeAtCurrentCursorAsync("Should be Heading 1");
        await Expect(DefaultPage.Heading1).ToHaveTextAsync("Should be Heading 1");
    }

    // ISSUE-011: Switching a new empty paragraph created via Enter to a heading works without crashing
    [Test]
    public async Task HeadingButtons_InEmptyParagraphAfterEnter_SwitchesBlockToHeading()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First");
        await Page.EnterAsync();
        await EditorMenu.ClickHeading(HeadingLevel.Level2);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Heading2).ToHaveCountAsync(1);

        await Page.TypeAtCurrentCursorAsync("Second");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("First");
        await Expect(DefaultPage.Heading2).ToHaveTextAsync("Second");
    }
}