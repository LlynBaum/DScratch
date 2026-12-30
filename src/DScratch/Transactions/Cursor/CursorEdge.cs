namespace DScratch.Transactions.Cursor;

public enum CursorEdge
{
    /// <summary>
    /// Start of the Block Element, or in case of a TextNode before the Character of the NodeId
    /// </summary>
    Start,
    
    /// <summary>
    /// End of the Block Element, or in case of a TextNode after the Character of the NodeId
    /// </summary>
    End,
}