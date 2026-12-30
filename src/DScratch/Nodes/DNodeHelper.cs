namespace DScratch.Nodes;

public static class DNodeHelper
{
    internal static int GetTextLength(DNode node)
    {
        var walker = new TreeWalker<TextNode>(node);
        var length = 0;
            
        var current = walker.NextNode();
        while (current is not null)
        {
            length += current.Length;
            current = walker.NextNode();
        }

        return length;
    }
}