using System.Globalization;
using DScratch.Nodes;

namespace DScratch;

public static class GraphemeHelper
{
    public static int GetNextTextElementLength(TextNode textNode)
    {
        return StringInfo.GetNextTextElementLength(textNode.TextContent.AsSpan());
    }
    
    public static int CalculateOffsetBeforeGrapheme(TextNode textNode, long offset)
    {
        var charactersInfo = StringInfo.ParseCombiningCharacters(textNode.TextContent);
        return charactersInfo.LastOrDefault(i => i <= offset, 0);
    }
    
    public static int CalculateOffsetAfterGrapheme(TextNode textNode, long offset)
    {
        var charactersInfo = StringInfo.ParseCombiningCharacters(textNode.TextContent);
        return charactersInfo.FirstOrDefault(i => i >= offset, textNode.Length);
    }
}