using DScratch.E2E.Framework;
using DScratch.Interactions;

namespace DScratch.E2E.Tests;

public class DeleteTextTests : PlaywrightTestBase
{
    protected override bool EnableTracing => true;

    [Test]
    public async Task DeleteBackward_DoesNothing_WithNoPreviousParagraph()
    {
        await DefaultPage.ClickAsync();

        await Page.BackspaceAsync();
        await Expect(DefaultPage.Paragraph).ToBeVisibleAsync();
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-1"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }
    
    [Test]
    public async Task DeleteForward_DoesNothing_WithNoFollowedParagraph()
    {
        await DefaultPage.ClickAsync();
        await Page.DelAsync();

        await Expect(DefaultPage.Paragraph).ToBeVisibleAsync();
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-1"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }
    
    [Test]
    public async Task DeleteBackward_DeletesCharacterToLeftOfCursor()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("abc");
        await Page.SetCursorAsync("Darki-2", 2);

        await Page.BackspaceAsync();
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("c");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    public async Task DeleteForward_DeletesCharacterToRightOfCursor()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abc");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("abc");
        await Page.SetCursorAsync("Darki-2", 1);

        await Page.DelAsync();
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("c");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    public async Task DeleteWordBackward_DeletesWordToLeftOfCursor()
    {
        const string text = "  abc  d";
        
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync(text);
        await Page.SetCursorAsync("Darki-2", text.Length - 1);

        await Page.BackspaceAsync(true);
        await Expect(DefaultPage.Paragraph.AllChildren).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("   ");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("d");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(2));
        }
    }
    
    [Test]
    public async Task DeleteWordForward_DeletesWordToRightOfCursor()
    {
        const string text = "d  abc  ";
        
        // Click into the empty contenteditable area to focus it
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync(text);
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync(text);
        await Page.SetCursorAsync("Darki-2", 1);

        await Page.DelAsync(true);
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("d");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("   ");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteBackward_AtOnlyParagraph_DoesNoting(bool ctrl)
    {
        await DefaultPage.ClickAsync();

        await Page.BackspaceAsync(ctrl);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-1"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }
    
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteBackward_AtStartOfParagraph_DeletesParagraph(bool ctrl)
    {
        await DefaultPage.ClickAsync();
        await DefaultPage.PressAsync("Enter");

        await Page.BackspaceAsync(ctrl);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }

    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteBackward_AtStartOfParagraphWithText_DeletesParagraph(bool ctrl)
    {
        await DefaultPage.ClickAsync();
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("a");
        await Page.SetCursorAsync("Darki-3", 0);

        await Page.BackspaceAsync(ctrl);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("a");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-3"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }

    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteForward_AtOnlyParagraph_DoesNoting(bool ctrl)
    {
        await DefaultPage.ClickAsync();

        await Page.DelAsync(ctrl);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-1"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }
    
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteForward_AtStartOfParagraph_DeletesParagraph(bool ctrl)
    {
        await DefaultPage.ClickAsync();
        await Page.EnterAsync();
        await Page.SetCursorAsync("Darki-2", 0);

        await Page.DelAsync(ctrl);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
        }
    }

    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteForward_AtEndOfParagraphWithText_DeletesParagraph(bool ctrl)
    {
        await DefaultPage.ClickAsync();
        await Page.EnterAsync();
        await Page.SetCursorAsync("Darki-2", 0);
        await Page.TypeAtCurrentCursorAsync("a");

        await Page.DelAsync(ctrl);
        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("a");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-3"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteBackward_ReplaceTextSelectionWithTypedText_AndMergeParagraphs(bool ctrl)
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

        await Page.BackspaceAsync(ctrl);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("gh");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(2));
        }
    }
    
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteForward_ReplaceTextSelectionWithTypedText_AndMergeParagraphs(bool ctrl)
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

        await Page.DelAsync(ctrl);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph.TextSpan.First).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.TextSpan.Last).ToHaveTextAsync("gh");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(2));
        }
    }

    // ISSUE-001: Backspace splits multi-byte emoji UTF-16 surrogate pairs
    [Test]
    public async Task DeleteBackward_DeletesMultiByteEmojiCompletely()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Hello 🚀 world");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hello 🚀 world");

        for (var i = 0; i < 6; i++)
        {
            await Page.Keyboard.PressAsync("ArrowLeft");
        }

        await Page.BackspaceAsync();

        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hello  world");
    }

    // ISSUE-001: Forward Delete splits multi-byte emoji UTF-16 surrogate pairs
    [Test]
    public async Task DeleteForward_DeletesMultiByteEmojiCompletely()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Hi 🚀!");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hi 🚀!");

        await Page.Keyboard.PressAsync("Home");
        for (var i = 0; i < 3; i++)
        {
            await Page.Keyboard.PressAsync("ArrowRight");
        }

        await Page.DelAsync();

        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Hi !");
    }

    // ISSUE-002: Ctrl+A across multiple paragraphs then Backspace/Delete
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task DeleteSelection_AfterCtrlAAcrossMultipleParagraphs_ClearsDocument(bool useDeleteKey)
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First line");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Second line");

        await Page.Keyboard.PressAsync("Control+a");
        if (useDeleteKey)
        {
            await Page.DelAsync();
        }
        else
        {
            await Page.BackspaceAsync();
        }

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("");
    }

    // ISSUE-003: Cross-paragraph selection starting at end of Paragraph 1 preserves unselected tail of Paragraph 2
    [Test]
    public async Task DeleteBackward_CrossParagraphSelectionStartingAtEndOfFirstParagraph_PreservesUnselectedTail()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First line");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Second line");

        for (var i = 0; i < 4; i++)
        {
            await Page.Keyboard.PressAsync("ArrowLeft");
        }

        await Page.Keyboard.PressAsync("Shift+ArrowUp");
        await Page.BackspaceAsync();

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("First lineline");
    }

    // ISSUE-005: Ctrl+Delete at offset 0 of a paragraph deletes the first word without throwing
    [Test]
    public async Task DeleteWordForward_AtStartOfParagraph_DeletesFirstWord()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Alpha beta gamma");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("Alpha beta gamma");

        await Page.Keyboard.PressAsync("Home");
        await Page.DelAsync(ctrl: true);

        await Expect(DefaultPage.Paragraph).Not.ToContainTextAsync("Alpha");
        await Expect(DefaultPage.Paragraph).ToContainTextAsync("beta gamma");
    }

    // ISSUE-006: Removing an empty paragraph above a heading preserves the heading block type
    [Test]
    public async Task DeleteBackward_AtStartOfHeadingBelowEmptyParagraph_PreservesHeadingType()
    {
        await DefaultPage.ClickAsync();
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Important Heading");
        await EditorMenu.ClickHeading(HeadingLevel.Level1);

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(1);
        await Expect(DefaultPage.Heading1).ToHaveTextAsync("Important Heading");

        await Page.Keyboard.PressAsync("Home");
        await Page.BackspaceAsync();

        await Expect(DefaultPage.Paragraph).ToHaveCountAsync(0);
        await Expect(DefaultPage.Heading1).ToHaveCountAsync(1);
        await Expect(DefaultPage.Heading1).ToHaveTextAsync("Important Heading");
    }
}