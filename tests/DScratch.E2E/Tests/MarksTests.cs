using DScratch.E2E.Framework;
using DScratch.Interactions;

namespace DScratch.E2E.Tests;

public class MarksTests : PlaywrightTestBase
{
    [Test]
    public async Task BoldButtons_MakesSelectionBold()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("test");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("test");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-7",
            FocusOffset = 2,
        });
        
        await EditorMenu.ClickBold();

        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(0)).Not.ToHaveCSSAsync("font-weight", "700");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(1)).ToHaveTextAsync("st");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
        
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.Last.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "700");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(1)).ToHaveTextAsync("st");
        await Expect(DefaultPage.Paragraph.Last.TextSpan.Nth(1)).Not.ToHaveCSSAsync("font-weight", "700");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-11"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-7"));
            Assert.That(selection.FocusOffset, Is.EqualTo(2));
        }
    }
    
    [Test]
    public async Task ItalicButtons_MakesSelectionItalic()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("test");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("test");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-7",
            FocusOffset = 2,
        });
        
        await EditorMenu.ClickItalic();

        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(0)).Not.ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(1)).ToHaveTextAsync("st");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "italic");
        
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.Last.TextSpan.Nth(0)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.First.TextSpan.Nth(1)).ToHaveTextAsync("st");
        await Expect(DefaultPage.Paragraph.Last.TextSpan.Nth(1)).Not.ToHaveCSSAsync("font-style", "italic");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-11"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-7"));
            Assert.That(selection.FocusOffset, Is.EqualTo(2));
        }
    }
    
    [Test]
    public async Task ItalicAndBold_ClickBothAndBothStylesAreApplied()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("test");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 1,
            FocusId = "Darki-2",
            FocusOffset = 3
        });
        
        await EditorMenu.ClickItalic();
        await EditorMenu.ClickBold();

        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("t");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).Not.ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).Not.ToHaveCSSAsync("font-weight", "700");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("es");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("t");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).Not.ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).Not.ToHaveCSSAsync("font-weight", "700");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-6"));
            Assert.That(selection.FocusOffset, Is.EqualTo(2));
        }
    }

    [Test]
    public async Task BoldButton_WhenSelectionHasMixedMarks()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abcd");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 0,
            FocusId = "Darki-2",
            FocusOffset = 2
        });
        await EditorMenu.ClickItalic();

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-6",
            AnchorOffset = 0,
            FocusId = "Darki-6",
            FocusOffset = 2
        });
        await EditorMenu.ClickBold();

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 1,
            FocusId = "Darki-6",
            FocusOffset = 1
        });
        await EditorMenu.ClickBold();
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("a");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "400");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("b");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("c");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-style", "normal");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-weight", "700");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(3)).ToHaveTextAsync("d");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(3)).ToHaveCSSAsync("font-style", "normal");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(3)).ToHaveCSSAsync("font-weight", "700");
        
        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-8"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-6"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    public async Task BoldButton_WhenSelectionOverTextWithMiddleHasMarks()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("abcdef");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-2",
            FocusOffset = 4
        });
        await EditorMenu.ClickBold();

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 0,
            FocusId = "Darki-12",
            FocusOffset = 2
        });
        await EditorMenu.ClickItalic();

        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("ab");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "400");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("cd");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("ef");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-weight", "400");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-2"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(0));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-12"));
            Assert.That(selection.FocusOffset, Is.EqualTo(2));
        }
    }
    
    [Test]
    public async Task BoldButtons_SetsPendingMark()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("tet");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-2",
            FocusOffset = 2,
        });
        
        await Expect(EditorMenu.Bold).Not.ToContainClassAsync("active");
        await EditorMenu.ClickBold();
        await Expect(EditorMenu.Bold).ToContainClassAsync("active");
        
        await Page.TypeAtCurrentCursorAsync("s");

        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "400");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("s");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("t");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-weight", "400");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-6"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    public async Task ItalicButtons_SetsPendingMark()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("tet");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-2",
            FocusOffset = 2,
        });
        
        await Expect(EditorMenu.Italic).Not.ToContainClassAsync("active");
        await EditorMenu.ClickItalic();
        await Expect(EditorMenu.Italic).ToContainClassAsync("active");
        
        await Page.TypeAtCurrentCursorAsync("s");

        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-style", "normal");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("s");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("t");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-style", "normal");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-6"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    public async Task BoldButtons_SetsPendingRemoval()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("tet");

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 0,
            FocusId = "Darki-2",
            FocusOffset = 3,
        });
        await EditorMenu.ClickBold();
        
        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-2",
            FocusOffset = 2,
        });
        
        await Expect(EditorMenu.Bold).ToContainClassAsync("active");
        await EditorMenu.ClickBold();
        await Expect(EditorMenu.Bold).Not.ToContainClassAsync("active");
        
        await Page.TypeAtCurrentCursorAsync("s");

        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "700");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("s");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "400");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("t");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-weight", "700");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-6"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }
    
    [Test]
    public async Task ItalicButtons_SetsPendingRemoval()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("tet");
        
        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 0,
            FocusId = "Darki-2",
            FocusOffset = 3,
        });
        await EditorMenu.ClickItalic();

        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.None,
            AnchorId = "Darki-2",
            AnchorOffset = 2,
            FocusId = "Darki-2",
            FocusOffset = 2,
        });
        
        await Expect(EditorMenu.Italic).ToContainClassAsync("active");
        await EditorMenu.ClickItalic();
        await Expect(EditorMenu.Italic).Not.ToContainClassAsync("active");
        
        await Page.TypeAtCurrentCursorAsync("s");

        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("te");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("s");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "normal");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("t");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-style", "italic");

        var selection = await GetCursorPositionAsync();
        Assert.That(selection, Is.Not.Null);
        using (Assert.EnterMultipleScope())
        {
            Assert.That(selection.AnchorId, Is.EqualTo("Darki-6"));
            Assert.That(selection.AnchorOffset, Is.EqualTo(1));
            Assert.That(selection.FocusId, Is.EqualTo("Darki-6"));
            Assert.That(selection.FocusOffset, Is.EqualTo(1));
        }
    }

    [Test]
    public async Task FormatingInEmptyBlock_WorksAsExpected()
    {
        await DefaultPage.ClickAsync();

        // Set Bold/Italic and unset again
        await EditorMenu.ClickBold();
        await EditorMenu.ClickItalic();
        await Expect(EditorMenu.Bold).ToContainClassAsync("active");
        await Expect(EditorMenu.Italic).ToContainClassAsync("active");
        
        await EditorMenu.ClickBold();
        await EditorMenu.ClickItalic();
        await Expect(EditorMenu.Bold).Not.ToContainClassAsync("active");
        await Expect(EditorMenu.Italic).Not.ToContainClassAsync("active");
        
        // Typing will inherit from block
        await EditorMenu.ClickBold();
        await EditorMenu.ClickItalic();

        await Page.TypeAtCurrentCursorAsync("abc");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("abc");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCSSAsync("font-weight", "700");
    }
    
    [Test]
    public async Task FormatedBlock_CanRevertStyling()
    {
        await DefaultPage.ClickAsync();
        
        await EditorMenu.ClickBold();
        await EditorMenu.ClickItalic();

        await Page.TypeAtCurrentCursorAsync("abcd");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveTextAsync("abcd");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCSSAsync("font-style", "italic");
        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCSSAsync("font-weight", "700");
        
        await Page.SetSelectionAsync(new SelectionInfo
        {
            Direction = SelectionDirection.Forward,
            AnchorId = "Darki-2",
            AnchorOffset = 1,
            FocusId = "Darki-2",
            FocusOffset = 3,
        });
        await EditorMenu.ClickBold();
        await EditorMenu.ClickItalic();
        
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("bc");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-style", "normal");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "400");
    }

    // ISSUE-007: Formatting a selection ending at the end of a span does not crash or desync CRDT
    [Test]
    [TestCase(false)]
    [TestCase(true)]
    public async Task BoldButton_WhenSelectionEndsAtEndOfSpan_MakesSelectedSuffixBold(bool forwardSelection)
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("HelloWorld");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("HelloWorld");

        if (forwardSelection)
        {
            for (var i = 0; i < 5; i++)
            {
                await Page.Keyboard.PressAsync("ArrowLeft");
            }

            for (var i = 0; i < 5; i++)
            {
                await Page.Keyboard.PressAsync("Shift+ArrowRight");
            }
        }
        else
        {
            for (var i = 0; i < 5; i++)
            {
                await Page.Keyboard.PressAsync("Shift+ArrowLeft");
            }
        }

        await EditorMenu.ClickBold();

        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCountAsync(2);
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("Hello");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "400");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("World");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
    }

    // ISSUE-008: Mid-span keyboard selection formats exact selected characters (not off-by-one to the left)
    [Test]
    public async Task BoldButton_OnMidSpanKeyboardSelection_FormatsExactSelectedCharacters()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("0123456789");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("0123456789");

        await Page.Keyboard.PressAsync("Home");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Page.Keyboard.PressAsync("Shift+ArrowRight");
        await Page.Keyboard.PressAsync("Shift+ArrowRight");
        await Page.Keyboard.PressAsync("Shift+ArrowRight");

        await EditorMenu.ClickBold();

        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCountAsync(3);
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveTextAsync("01");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(0)).ToHaveCSSAsync("font-weight", "400");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveTextAsync("234");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(1)).ToHaveCSSAsync("font-weight", "700");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveTextAsync("56789");
        await Expect(DefaultPage.Paragraph.TextSpan.Nth(2)).ToHaveCSSAsync("font-weight", "400");
    }

    // ISSUE-009: Ctrl+A in a single paragraph then Bold formats the entire paragraph
    [Test]
    public async Task BoldButton_AfterCtrlAInSingleParagraph_MakesEntireParagraphBold()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First paragraph");
        await Expect(DefaultPage.Paragraph).ToHaveTextAsync("First paragraph");

        await Page.Keyboard.PressAsync("Control+a");
        await EditorMenu.ClickBold();

        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCSSAsync("font-weight", "700");
    }

    // ISSUE-009: Ctrl+A across multiple paragraphs then Bold formats all paragraphs
    [Test]
    public async Task BoldButton_AfterCtrlAAcrossMultipleParagraphs_MakesAllParagraphsBold()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("First paragraph");
        await Page.EnterAsync();
        await Page.TypeAtCurrentCursorAsync("Second paragraph");

        await Page.Keyboard.PressAsync("Control+a");
        await EditorMenu.ClickBold();

        await Expect(DefaultPage.Paragraph.First.TextSpan).ToHaveCSSAsync("font-weight", "700");
        await Expect(DefaultPage.Paragraph.Last.TextSpan).ToHaveCSSAsync("font-weight", "700");
    }

    // ISSUE-010: Toolbar Bold/Italic active states stay in sync with caret position
    [Test]
    public async Task ToolbarActiveStates_ReflectFormattingAtCaretPosition()
    {
        await DefaultPage.ClickAsync();
        await Page.TypeAtCurrentCursorAsync("Plain ");
        await EditorMenu.ClickBold();
        await Page.TypeAtCurrentCursorAsync("Bold ");
        await EditorMenu.ClickBold();
        await EditorMenu.ClickItalic();
        await Page.TypeAtCurrentCursorAsync("Italic");

        await Expect(DefaultPage.Paragraph.TextSpan).ToHaveCountAsync(3);

        // Caret at end of "Italic" (font-weight: normal; font-style: italic)
        await Expect(EditorMenu.Bold).Not.ToContainClassAsync("active");
        await Expect(EditorMenu.Italic).ToContainClassAsync("active");

        // Move caret into "Plain "
        await Page.Keyboard.PressAsync("Home");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Page.Keyboard.PressAsync("ArrowRight");
        await Expect(EditorMenu.Bold).Not.ToContainClassAsync("active");
        await Expect(EditorMenu.Italic).Not.ToContainClassAsync("active");

        // Move caret into "Bold "
        for (var i = 0; i < 5; i++)
        {
            await Page.Keyboard.PressAsync("ArrowRight");
        }
        await Expect(EditorMenu.Bold).ToContainClassAsync("active");
        await Expect(EditorMenu.Italic).Not.ToContainClassAsync("active");
    }
}