# Exploratory Testing Report: DScratch Text Editor

| Field | Value |
|-------|-------|
| **Date** | 2026-12-23 |
| **App URL** | https://localhost:7131/ |
| **Session** | `dscratch-qa` |
| **Scope** | Deep testing of Areas 1–6 (Input/Selection, Paragraphs, Deletion & Mixed-Block Merging, Marks & Toolbar, Block Types, Links); light pass on Area 7 (Pagination) & Area 9 (Browser Resilience). Area 8 (Debug Panel) skipped. |

## Summary

| Severity | Count |
|----------|-------|
| Critical | 3 |
| High | 6 |
| Medium | 4 |
| Low | 1 |
| **Total** | **14** |

## Test Coverage Checklist

- [x] 1. Core Text Input, Caret & Selection (deep)
- [x] 2. Paragraphs & Line Splitting (`Enter`) (deep)
- [x] 3. Deletion (`Backspace`, `Delete`, `Ctrl+Backspace`, `Ctrl+Delete`) & Mixed-Block Merging (deep)
- [x] 4. Inline Formatting Marks & Toolbar Sync (Bold, Italic, ColorPicker, Clear Color) (deep)
- [x] 5. Block Types (`Paragraph`, `H1`–`H6`) (deep)
- [x] 6. Links (`Add Link`, `Link Settings`, Editing, Navigation) (deep)
- [x] 7. A4 Pagination, Overflow Splitting & Merging (light pass)
- [x] 9. Browser Quirks & Unsupported Actions (resilience check)

## What Worked Well

- **Rapid typing & basic input**: 62-character rapid burst typed with zero dropped or reordered characters; `Home`/`End`/arrows and mid-text insertion worked cleanly.
- **Paragraph splitting (`Enter`)**: Start/middle/end paragraph splits, consecutive empty paragraphs (with proper visual line height), heading splits, and mid-to-mid multi-block `Enter` all worked cleanly.
- **Mixed-block merging**: Merging non-empty `H1`+`P`, `P`+`H1`, `H1`+`H2`, and 3-block (`H1`+`P`+`H2`) selections via `Backspace`, `Delete`, `Ctrl+Backspace`, and `Ctrl+Delete` all merged cleanly and preserved the upper block's type.
- **Block types (non-empty)**: All `H1`–`H6` and `Paragraph` styles rendered a clean typography hierarchy; forward & backward multi-block switching and inline-mark preservation across `P` ↔ `H1` worked with zero errors.
- **Links (core paths)**: Adding links on collapsed carets (including empty paragraphs) and mid-span selections (with clean fake selection highlight and hidden Display Text field), submitting via `Enter`, editing URL + `Open in new Tab`, and direct **Remove Link** all worked smoothly.
- **Pagination (light pass)**: Overflowing content automatically created Page 2 cleanly with zero console errors.
- **Browser resilience**: Unhandled shortcuts (`Ctrl+B/I/C/X/V/Z/Y`) were safely intercepted by `beforeinput` with zero console errors and zero DOM/CRDT desync.

## Issues

### ISSUE-001: Backspace and Delete split multi-byte emoji (UTF-16 surrogate pairs), leaving a broken replacement character (``)

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-001-emoji-surrogate.webm](videos/issue-001-emoji-surrogate.webm) |

**Description**

Pressing `Backspace` immediately after a non-BMP Unicode character such as an emoji (`🚀`, which occupies 2 UTF-16 code units) deletes only a single UTF-16 code unit instead of the full grapheme/code point, leaving a lone surrogate rendered as the Unicode replacement character (``). Forward `Delete` immediately before `🚀` exhibits the exact same bug (`"Hi 🚀!"` becomes `"Hi !"`).

**Repro Steps**

1. Click inside the empty editor canvas.
   ![Step 1](screenshots/issue-001-step-1.png)

2. Type `Hello 🚀 world`.
   ![Step 2](screenshots/issue-001-step-2.png)

3. Move the caret right after `🚀` (6× `ArrowLeft`) and press `Backspace` once.

4. **Observe:** Only half of the emoji is deleted, leaving `Hello  world` in the document (forward `Delete` before `🚀` reproduces the same issue).
   ![Result](screenshots/issue-001-result.png)

---

### ISSUE-002: Deleting or typing over `Ctrl+A` (or any cross-block selection reaching the end of the last block) throws `InvalidOperationException` and does nothing

| Field | Value |
|-------|-------|
| **Severity** | critical |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-002-ctrl-a-delete-crash.webm](videos/issue-002-ctrl-a-delete-crash.webm) |

**Description**

When the document has 2 or more paragraphs and the user selects across blocks ending at the very end of the final block (most commonly `Ctrl+A`, or Shift+selecting from Paragraph 1 to the end of Paragraph 2), pressing `Backspace`, `Delete`, or typing replacement text fails with an unhandled C# exception:

```text
System.InvalidOperationException: Node does not have a Block Parent.
   at DScratch.Nodes.DNode.GetNearestBlock() in src/DScratch/Nodes/DNode.cs:line 164
   at DScratch.Interactions.EventHandlers.Common.DeleteSelection.DeleteAndMerge(NodeSelection nodeSelection, ITransaction transaction) in src/DScratch/Interactions/EventHandlers/Common/DeleteSelection.cs:line 75
```

Nothing in the document is deleted or replaced. Note that `Ctrl+A` → `Backspace` works in a single-paragraph document, and partial mid-paragraph to mid-paragraph selections work; the crash occurs when the selection spans blocks and consumes the entire final block's text node.

**Repro Steps**

1. Click the editor, type `First line`, press `Enter`, and type `Second line`.
   ![Step 1](screenshots/issue-002-step-1.png)

2. Press `Ctrl+A` to select the entire document.
   ![Step 2](screenshots/issue-002-step-2.png)

3. Press `Backspace` (or type `New text`).

4. **Observe:** The document remains unchanged (`First line` / `Second line`) and the console logs `System.InvalidOperationException: Node does not have a Block Parent.` on every keypress.
   ![Result](screenshots/issue-002-result.png)

---

### ISSUE-003: Cross-paragraph selection starting at the end of Paragraph 1 silently deletes the unselected remainder of Paragraph 2

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-003-cross-para-tail-deleted.webm](videos/issue-003-cross-para-tail-deleted.webm) |

**Description**

When a cross-paragraph selection starts at the exact end offset of Paragraph 1 and ends partway through Paragraph 2 (e.g., selecting `"Second "` and the line break before it, leaving `"line"` unselected), pressing `Backspace` deletes **both** the selected text **and** the unselected remainder `"line"` of Paragraph 2, causing silent data loss (`"First line"` instead of `"First lineline"`).

**Repro Steps**

1. Click the editor, type `First line`, press `Enter`, and type `Second line`.
   ![Step 1](screenshots/issue-003-step-1.png)

2. Move 4 characters left (caret before `line` in `Second line`) and press `Shift+ArrowUp` so the selection spans from the end of `First line` to `Second ` (leaving `line` unselected).
   ![Step 2](screenshots/issue-003-step-2.png)

3. Press `Backspace`.

4. **Observe:** The unselected text `line` is also deleted, leaving only `First line` instead of `First lineline`.
   ![Result](screenshots/issue-003-result.png)

---

### ISSUE-004: Clicking empty page area below text moves the caret to the start of the last paragraph instead of the end

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | ux |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-004-click-canvas-caret-start.webm](videos/issue-004-click-canvas-caret-start.webm) |

**Description**

Clicking the empty white area of the document page below existing text is expected to place the caret at the **end** of the document so the user can continue appending. Instead, it places the caret at offset `0` (the very **beginning**) of the last `<p>` element. Typing immediately prepends text (`ENDHello world` instead of `Hello worldEND`). Furthermore, if a heading (`<h1>`–`<h6>`) follows a `<p>`, clicking empty space below the heading jumps the caret back up to the beginning of the last `<p>`.

**Repro Steps**

1. Click the editor and type `Hello world`.
   ![Step 1](screenshots/issue-004-step-1.png)

2. Click in the empty white space of the page below the text.
   ![Step 2](screenshots/issue-004-step-2.png)

3. Type `END`.

4. **Observe:** `END` is inserted at the start of the paragraph (`ENDHello world`) instead of at the end (`Hello worldEND`).
   ![Result](screenshots/issue-004-result.png)

---

### ISSUE-005: `Ctrl+Delete` at the beginning of any paragraph throws `InvalidOperationException` and deletes nothing

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-005-ctrl-delete-start-crash.webm](videos/issue-005-ctrl-delete-start-crash.webm) |

**Description**

Pressing `Ctrl+Delete` (`deleteWordForward`) when the caret is at offset `0` (the start of any paragraph, including the first or subsequent paragraphs) throws an unhandled exception in C# and leaves the text unchanged:

```text
System.InvalidOperationException: InvalidOperation_NoValue
   at System.Nullable`1[DScratch.NodeId].get_Value()
   at DScratch.Interactions.EventHandlers.Events.DeleteWordForwardHandler.GetDeleteEnd() in src/DScratch/Interactions/EventHandlers/Events/DeleteWordForwardHandler.cs:line 71
```

Mid-word `Ctrl+Delete` (offset > 0) works normally.

**Repro Steps**

1. Click the editor and type `Alpha beta gamma`.
   ![Step 1](screenshots/issue-005-step-1.png)

2. Press `Home` to move the caret to the very beginning of the line (before `Alpha`).
   ![Step 2](screenshots/issue-005-step-2.png)

3. Press `Ctrl+Delete`.

4. **Observe:** Nothing is deleted (`Alpha beta gamma` remains) and the console logs `InvalidOperation_NoValue` from `DeleteWordForwardHandler.GetDeleteEnd()`.
   ![Result](screenshots/issue-005-result.png)

---

### ISSUE-006: Removing an empty paragraph above a Heading destroys the Heading type and converts it to a Paragraph

| Field | Value |
|-------|-------|
| **Severity** | low |
| **Category** | ux |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-006-empty-p-above-h1-merge.webm](videos/issue-006-empty-p-above-h1-merge.webm) |

**Description**

When an empty `<p>` exists above a Heading (`<h1>`–`<h6>`), pressing `Backspace` at the start of the Heading (or pressing `Delete` inside the empty `<p>`) merges the Heading's text into the empty `<p>` and deletes the Heading node—converting `<h1>Important Heading</h1>` into `<p>Important Heading</p>`. In standard rich text editors (Google Docs, Word, Notion), removing a blank line above a heading removes the empty paragraph while preserving the heading's block type.

*(Note: Merging non-empty mixed blocks like `H1`+`P`, `P`+`H1`, and `H1`+`H2` via `Backspace`, `Delete`, `Ctrl+Backspace`, `Ctrl+Delete`, and mid-block range selections all worked cleanly and preserved the top block's type.)*

**Repro Steps**

1. Click the editor, press `Enter` to leave an empty first paragraph, type `Important Heading`, and click **Heading 1**.
   ![Step 1](screenshots/issue-006-step-1.png)

2. Press `Home` to place the caret at the beginning of `Important Heading`.
   ![Step 2](screenshots/issue-006-step-2.png)

3. Press `Backspace` to remove the blank line above the heading.

4. **Observe:** The blank line disappears, but `Important Heading` loses its Heading 1 formatting and becomes a plain `<p>`.
   ![Result](screenshots/issue-006-result.png)

---

### ISSUE-007: Applying Bold, Italic, or Color to a selection ending at the end of a span throws an unhandled WASM crash and desyncs the CRDT from the DOM

| Field | Value |
|-------|-------|
| **Severity** | critical |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-007-end-of-span-mark-crash.webm](videos/issue-007-end-of-span-mark-crash.webm) |

**Description**

Whenever a range selection starts partway through a text span and ends at the very end of that span (e.g., selecting `World` in `HelloWorld`, forward or backward), clicking **Bold**, **Italic**, or picking a **Color** throws an unhandled Blazor WebAssembly exception:

```text
System.ArgumentException: Start and End node must be of the same parent.
   at DScratch.Transactions.Steps.UpdateMarkStep.Execute(IRunningTransaction transaction, DScratchDocument document) in src/DScratch/Transactions/Steps/UpdateMarkStep.cs:line 36
```

Worse, because `DTransaction.Commit()` executes earlier `SplitTextStep` mutations in-place before `UpdateMarkStep` throws without rollback, the C# CRDT tree is left **permanently desynced** from the browser DOM (subsequent edits like `Enter` can duplicate text across paragraphs).

**Repro Steps**

1. Click the editor and type `HelloWorld`.
   ![Step 1](screenshots/issue-007-step-1.png)

2. Select `World` (5× `Shift+ArrowLeft`, or forward from offset 5 to 10).
   ![Step 2](screenshots/issue-007-step-2.png)

3. Click the **Bold** toolbar button (or **Italic** / **ColorPicker**).

4. **Observe:** `World` does not become bold, the **B** button highlights anyway, an unhandled `ArgumentException` crashes the Blazor component render, and the CRDT is left out of sync with the DOM.
   ![Result](screenshots/issue-007-result.png)

---

### ISSUE-008: Mid-span inline formatting (Bold, Italic, Color, Clear Color) is off by one character to the left

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-008-mark-off-by-one.webm](videos/issue-008-mark-off-by-one.webm) |

**Description**

Applying any inline mark (**Bold**, **Italic**, **Color**, or **Clear Color**) to a selection starting at offset `N > 0` inside a text node formats starting at offset `N - 1`, unintentionally styling one extra unselected character to the left. For example, selecting `234` (offsets 2..5) in `0123456789` bolds `1234` (offsets 1..5); selecting `Bold` in `Plain Bold Italic` bolds ` Bold` (including the preceding space).

**Repro Steps**

1. Click the editor, type `0123456789`, press `Home`, press `ArrowRight` × 2, and press `Shift+ArrowRight` × 3 to select exactly `234`.
   ![Step 1](screenshots/issue-008-step-1.png)

2. Click **Bold**.

3. **Observe:** `1234` becomes bold instead of `234` (`<span>0</span><span style="font-weight: bold;">1234</span><span>56789</span>`).
   ![Result](screenshots/issue-008-result.png)

---

### ISSUE-009: Formatting a full selection (`Ctrl+A`) does nothing on a single paragraph and only formats the first paragraph across multiple paragraphs

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-009-ctrl-a-bold-broken.webm](videos/issue-009-ctrl-a-bold-broken.webm) |

**Description**

1. In a single-paragraph document, pressing `Ctrl+A` (selecting the entire span from offset `0` to `length`) and clicking **Bold** does nothing at all.
2. In a multi-paragraph document, pressing `Ctrl+A` and clicking **Bold** applies `font-weight: bold;` only to the first `<p>` block and leaves all subsequent paragraphs completely unformatted.

**Repro Steps**

1. Type `First paragraph` and press `Ctrl+A`.
   ![Step 1](screenshots/issue-009-step-1.png)

2. Click **Bold** — observe that `First paragraph` remains unformatted.
   ![Step 2](screenshots/issue-009-step-2.png)

3. Press `End`, press `Enter`, type `Second paragraph`, press `Ctrl+A`, and click **Bold**.

4. **Observe:** Only `First paragraph` becomes bold; `Second paragraph` remains unformatted.
   ![Result](screenshots/issue-009-result.png)

---

### ISSUE-010: Toolbar Bold/Italic active states stay out of sync with caret position, and toggling marks on an empty paragraph has no effect

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | ux |
| **URL** | https://localhost:7131/ |
| **Repro Video** | N/A |

**Description**

Three related toolbar/mark UX bugs were observed:
1. **Stuck `I` active state**: After toggling Italic on and typing italic text, moving the caret back into plain text (`Pl|ain`) or bold-only text (`B|old`) leaves the **I** button highlighted as active.
2. **False-positive `B` active state**: After toggling Bold off at a collapsed caret (creating a `<span style="font-weight: normal;">` span), the **B** button stays highlighted active inside that non-bold span (presumably checking presence of the `font-weight` mark key rather than checking if its value is `bold`).
3. **Empty paragraph**: Clicking **Bold** (or **Italic**) in an empty paragraph before typing has no effect — subsequent typed text renders plain.

**Repro Steps**

1. Type `Plain `, click **Bold**, type `Bold `, click **Bold** (off), click **Italic**, type `Italic`. Observe **both** `B` and `I` are highlighted active even though `Italic` is not bold.
   ![Caret in Italic](screenshots/area4-caret-in-italic.png)

2. Move the caret into `Pl|ain` (plain text). Observe **I** remains highlighted active.
   ![Caret in Plain](screenshots/area4-caret-in-plain.png)

3. Move the caret into `B|old` (bold-only text). Observe **I** still remains highlighted active alongside **B**.
   ![Caret in Bold](screenshots/area4-caret-in-bold.png)

---

### ISSUE-011: Clicking Heading 1–6 (or Paragraph) on an empty paragraph throws an unhandled Blazor WASM crash and does not change the block type

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-011-empty-block-heading-crash.webm](videos/issue-011-empty-block-heading-crash.webm) |

**Description**

When the caret is inside any empty paragraph (either the initial empty document or a new blank line created by pressing `Enter`), clicking **Heading 1**–**Heading 6** (or **Paragraph**) fails to change the block type and throws an unhandled Blazor WebAssembly exception:

```text
System.InvalidOperationException: Node does not have a Block Parent.
   at DScratch.Nodes.DNode.GetNearestBlock() in src/DScratch/Nodes/DNode.cs:line 164
   at DScratch.Interactions.CommandHandlers.Handlers.ChangeBlockTypeHandler.GetSelectedNodes(DScratchDocument document, SelectionInfo selectionInfo) in src/DScratch/Interactions/CommandHandlers/Handlers/ChangeBlockTypeHandler.cs:line 46
```

Users cannot select a heading style before typing on a fresh line — they must type text first, then switch the block type.

**Repro Steps**

1. Click inside an empty paragraph (either on initial load or after pressing `Enter`).
   ![Step 1](screenshots/issue-011-step-1.png)

2. Click **Heading 1** in the toolbar, then type `Should be Heading 1`.

3. **Observe:** The console throws an unhandled `System.InvalidOperationException: Node does not have a Block Parent.` and the typed text renders as a plain `<p>` instead of `<h1>`.
   ![Result](screenshots/issue-011-result.png)

---

### ISSUE-012: Pressing `Enter` inside or at the end of a link throws `InvalidOperationException` and traps the cursor inside the link

| Field | Value |
|-------|-------|
| **Severity** | high |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-012-enter-inside-link-crash.webm](videos/issue-012-enter-inside-link-crash.webm) |

**Description**

Pressing `Enter` while the caret is anywhere inside a link (middle or end of the link text) throws an unhandled exception in C# and fails to insert a new paragraph:

```text
System.InvalidOperationException: Can only insert text or inline elements into block node.
   at DScratch.Nodes.ParagraphNode.InsertChild(DNode node) in src/DScratch/Nodes/ParagraphNode.cs:line 14
   at DScratch.Transactions.Steps.InsertStep.Execute(IRunningTransaction transaction, DScratchDocument document) in src/DScratch/Transactions/Steps/InsertStep.cs:line 11
```

It appears `InsertParagraphHandler` uses the text node's grandparent (`ParagraphNode`) instead of `RootNode` when the text node is wrapped inside a `LinkNode`. When a link is at the end of a paragraph, typing continues extending the link and `Enter` fails, making it difficult to break out of the link onto a new line.

**Repro Steps**

1. Type `Visit `, click **Add Link**, enter Display Text `Example` and URL `https://example.com`, and submit.
   ![Step 1](screenshots/issue-012-step-1.png)

2. Leave the caret at the end of `Example` (or move inside `Exa|mple`) and press `Enter`.

3. **Observe:** No new paragraph is created and the console logs `System.InvalidOperationException: Can only insert text or inline elements into block node.`
   ![Result](screenshots/issue-012-result.png)

---

### ISSUE-013: Wrapping selected text at the end of a paragraph (or across multiple paragraphs) with **Add Link** crashes Blazor WASM

| Field | Value |
|-------|-------|
| **Severity** | critical |
| **Category** | functional |
| **URL** | https://localhost:7131/ |
| **Repro Video** | [issue-013-add-link-end-of-span-crash.webm](videos/issue-013-add-link-end-of-span-crash.webm) |

**Description**

While **Add Link** works cleanly on a collapsed caret or a mid-span selection (`Click` in `Hello Click World`), it crashes Blazor WebAssembly in two common selection cases:

1. **Selection reaching the end of a span/paragraph** (e.g., selecting `Click` in `Hello Click`):
   ```text
   System.InvalidOperationException: Right Origin Darki-1 has Parent Root but expected Darki-1
      at DScratch.Transactions.Steps.InsertStep.EnsureOriginExists(...) in src/DScratch/Transactions/Steps/InsertStep.cs:line 53
      at DScratch.Client.Pages.Editor.MenuBar.AddLinkPopover.SubmitLinkAsync()
   ```
2. **Selection spanning multiple paragraphs** (e.g., from Paragraph 1 into Paragraph 2):
   ```text
   System.ArgumentException: Start and End node must be of the same parent.
      at DScratch.Transactions.Steps.MoveRangeStep.Execute(...) in src/DScratch/Transactions/Steps/MoveRangeStep.cs:line 45
      at DScratch.Client.Pages.Editor.MenuBar.AddLinkPopover.SubmitLinkAsync()
   ```

*(Security note: the URL input also enables **Add Link** for `javascript:alert(1)` URLs rather than restricting to safe schemes like `http:`/`https:`/`mailto:`.)*

**Repro Steps**

1. Type `Hello Click` and select `Click` (the end of the line).
   ![Step 1](screenshots/issue-013-step-1.png)

2. Click **Add Link** and enter `https://end.dev`.
   ![Step 2](screenshots/issue-013-step-2.png)

3. Click the **Add Link** submit button.

4. **Observe:** The link is not created and an unhandled `System.InvalidOperationException` crashes Blazor WASM in the console.
   ![Result](screenshots/issue-013-result.png)

---

### ISSUE-014: Link Settings popover — **Remove Link** silently fails after editing URL/checkbox, and deleting all link text leaves an empty zombie `<a>`

| Field | Value |
|-------|-------|
| **Severity** | medium |
| **Category** | ux |
| **URL** | https://localhost:7131/ |
| **Repro Video** | N/A |

**Description**

Two Link Settings / link lifecycle UX issues were found:
1. **Remove Link fails after interacting with popover controls**: Clicking **Remove Link** immediately after placing the caret inside a link works properly. However, if the user first edits the URL input or toggles **Open in new Tab** inside the `Link Settings` popover and then clicks **Remove Link**, the popover closes **without** removing the `<a>` tag (because focus/selection moved out of the link when interacting with the popover inputs).
2. **Empty zombie `<a>` node**: Deleting all characters of a link via `Backspace` leaves an empty `<a href="..."></a>` element in the DOM with the `Link Settings` popover still open over it (requiring one extra `Backspace` to remove the empty `<a>`).

**Repro Steps**

1. Create a link (`Visit Example`) so the `Link Settings` popover opens.
   ![Link Settings Open](screenshots/area6-link-settings-open.png)

2. Edit the URL input or toggle **Open in new Tab**, then click **Remove Link**.

3. **Observe:** The popover closes, but `Example` remains wrapped in `<a href="...">` instead of being unwrapped into plain text.

---

