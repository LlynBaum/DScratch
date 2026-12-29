using DScratch.Client.Pages.Editor.Debugging;
using DScratch.Marks;
using DScratch.Nodes;

namespace DScratch.Tests.DScratchClientTests;

public class DebugTreePanelTests
{
    [Test]
    public void BuildTreeNodes_IncludesNodeMarksOrderedByKey()
    {
        var root = new RootNode();
        var paragraph = new ParagraphNode(new NodeId("c", 1), null, null);
        paragraph.SetMark(MarkKey.Color, "#ff0000");
        paragraph.SetMark(MarkKey.FontWeight, "bold");
        root.InsertChild(paragraph);

        var textNode = new TextNode(new NodeId("c", 2), null, null, "Hello");
        textNode.SetMark(MarkKey.FontStyle, "italic");
        paragraph.InsertChild(textNode);

        var plainTextNode = new TextNode(new NodeId("c", 3), textNode.LastId, null, " world");
        paragraph.InsertChild(plainTextNode);

        var nodes = DebugTreePanel.BuildTreeNodes(root);

        Assert.That(nodes, Has.Count.EqualTo(4));
        Assert.That(nodes[0].Marks, Is.Empty);

        Assert.That(nodes[1].Id, Is.EqualTo("c-1"));
        Assert.That(nodes[1].Marks, Has.Count.EqualTo(2));
        Assert.That(nodes[1].Marks[0], Is.EqualTo(new KeyValuePair<MarkKey, string>(MarkKey.FontWeight, "bold")));
        Assert.That(nodes[1].Marks[1], Is.EqualTo(new KeyValuePair<MarkKey, string>(MarkKey.Color, "#ff0000")));

        Assert.That(nodes[2].Id, Is.EqualTo("c-2"));
        Assert.That(nodes[2].Marks, Has.Count.EqualTo(1));
        Assert.That(nodes[2].Marks[0], Is.EqualTo(new KeyValuePair<MarkKey, string>(MarkKey.FontStyle, "italic")));

        Assert.That(nodes[3].Id, Is.EqualTo("c-3"));
        Assert.That(nodes[3].Marks, Is.Empty);
    }
}
