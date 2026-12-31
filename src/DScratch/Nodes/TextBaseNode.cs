namespace DScratch.Nodes;

public abstract class TextBaseNode(NodeId id, NodeId? origin, NodeId? rightOrigin, string content = "") 
    : DNode(id, origin, rightOrigin)
{
    public int Length => TextContent.Length;

    public string TextContent { get; private set; } = content;
    
    public override NodeId LastId => Length > 0 ? new NodeId(Id.Client, Id.Clock + Length - 1) : Id;
    
    internal override void InsertChild(DNode node)
    {
        throw new InvalidOperationException("TextNodes do not have child nodes.");
    }
    
    internal void AddText(string value)
    {
        TextContent += value;
    }
    
    internal TextBaseNode? Split(int offset)
    {
        if (offset is 0) return this;
        if (offset == Length) return null;

        var remainingText = TextContent[..offset];
        var otherText = TextContent[offset..];

        TextContent = remainingText;

        var newNode = CreateCopy(new NodeId(LastId.Client, LastId.Clock + 1), LastId, RightOrigin, otherText);
        newNode.CopyMarks(Marks);
        if (IsDeleted)
        {
            newNode.Delete();
        }

        RightOrigin = newNode.Id;
        
        var index = Parent!.ChildNodes
            .Index()
            .FirstOrDefault(n => n.Item.Id == Id)
            .Index;
        
        Parent.InsertAt(index + 1, newNode);
        return newNode;
    }

    protected abstract TextBaseNode CreateCopy(NodeId id, NodeId? origin, NodeId? rightOrigin, string content);
}