namespace DScratch.Transactions.Cursor;

public readonly record struct CursorTarget(NodeId NodeId, CursorEdge Edge)
{
    /// <summary>
    /// Start of the Block Element, or in case of a TextNode before the Character of the NodeId
    /// </summary>
    public static CursorTarget StartOf(NodeId nodeId) => new(nodeId, CursorEdge.Start);
    
    /// <summary>
    /// End of the Block Element, or in case of a TextNode after the Character of the NodeId
    /// </summary>
    public static CursorTarget EndOf(NodeId nodeId)   => new(nodeId, CursorEdge.End);
    
    /// <summary>
    /// Start of the Block Element, or in case of a TextNode before the Character of the NodeId
    /// </summary>
    /// <remarks>Readable aliases for characters vs. containers — <see cref="StartOf"/></remarks>
    public static CursorTarget Before(NodeId charId) => new(charId, CursorEdge.Start);
    
    /// <summary>
    /// End of the Block Element, or in case of a TextNode after the Character of the NodeId
    /// </summary>
    /// <remarks>Readable aliases for characters vs. containers — <see cref="EndOf"/></remarks>
    public static CursorTarget After(NodeId charId)  => new(charId, CursorEdge.End);
}