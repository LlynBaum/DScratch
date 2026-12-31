using System.Globalization;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch;

public static class GraphemeHelper
{
    public static int GetNextTextElementLength(TextLeaf textLeaf)
    {
        return StringInfo.GetNextTextElementLength(textLeaf.TextContent.AsSpan());
    }
    
    public static int CalculateOffsetBeforeGrapheme(TextLeaf textLeaf, long offset)
    {
        var charactersInfo = StringInfo.ParseCombiningCharacters(textLeaf.TextContent);
        return charactersInfo.LastOrDefault(i => i <= offset, 0);
    }
    
    public static int CalculateOffsetAfterGrapheme(TextLeaf textLeaf, long offset)
    {
        var charactersInfo = StringInfo.ParseCombiningCharacters(textLeaf.TextContent);
        return charactersInfo.FirstOrDefault(i => i >= offset, textLeaf.Length);
    }
}