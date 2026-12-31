using DScratch.Marks;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Nodes;

public abstract class DNode(NodeId id, NodeId? origin, NodeId? rightOrigin) : IDNode
{
    private readonly Dictionary<MarkKey, string> marks = new Dictionary<MarkKey, string>();

    private BlockNode? parent;
    
    public NodeId Id { get; } = id;

    public virtual NodeId LastId => Id;
    
    public NodeId? Origin { get; private set; } = origin;

    public NodeId? RightOrigin { get; protected set; } = rightOrigin;

    public bool IsDeleted { get; private set; }

    public bool IsVisible => !IsDeleted && (parent?.IsVisible ?? true);

    public BlockNode? ParentOrDefault => parent;

    public BlockNode Parent => parent ?? throw new InvalidOperationException("Node did not have a Parent. This might be the case if you tried to access the Parent of the 'Root' Node.");

    public IReadOnlyDictionary<MarkKey, string> Marks => marks;

    internal void Delete()
    {
        IsDeleted = true;
    }

    protected static void ClaimChild(DNode child, BlockNode parent)
    {
        child.parent = parent;
    }
    
    public void Relink(NodeId? origin, NodeId? rightOrigin)
    {
        parent?.RemoveChild(this);
        parent = null;
        Origin = origin;
        RightOrigin = rightOrigin;
    }

    public DNode? NextSibling()
    {
        if (parent is null) return null;
        var idx = Parent.ChildNodes.Index().First(n => n.Item.Id == Id).Index;
        return idx + 1 < Parent.ChildNodes.Count ? Parent.ChildNodes[idx + 1] : null;
    }
    
    public DNode? NextActiveSibling()
    {
        var next = NextSibling();
        if (next is null) return null;
        return !next.IsDeleted 
            ? next 
            : next.NextActiveSibling();
    }
    
    public NodeId? GetNextNodeId(NodeId current)
    {
        if (current.Client != Id.Client || current.Clock < Id.Clock || current.Clock > LastId.Clock)
        {
            throw new InvalidOperationException();
        }
        
        if (current.Clock == LastId.Clock)
        {
            return NextSibling()?.Id;
        }

        return new NodeId(current.Client, current.Clock + 1);
    }

    public DNode? PreviousSibling()
    {
        var idx = Parent.ChildNodes.Index().First(n => n.Item.Id == Id).Index;
        return idx > 0 ? Parent.ChildNodes[idx - 1] : null;
    }
    
    public DNode? PreviousActiveSibling()
    {
        var previous = PreviousSibling();
        if (previous is null) return null;
        return !previous.IsDeleted 
            ? previous 
            : previous.PreviousActiveSibling();
    }
    
    public NodeId? GetPreviousNodeId(NodeId current)
    {
        if (current.Client != Id.Client || current.Clock < Id.Clock || current.Clock > LastId.Clock)
        {
            throw new InvalidOperationException();
        }
        
        if (current.Clock == Id.Clock)
        {
            return PreviousSibling()?.LastId;
        }

        return new NodeId(current.Client, current.Clock - 1);
    }
    
    internal void CopyMarks(IEnumerable<KeyValuePair<MarkKey, string>> initMarks)
    {
        marks.Clear();
        foreach (var initMark in initMarks)
        {
            marks[initMark.Key] = initMark.Value;
        }
    }
    
    internal void SetMark(MarkKey key, string value)
    {
        marks[key] = value;
    }

    internal void RemoveMark(MarkKey key)
    {
        marks.Remove(key);
    }

    public override string ToString()
    {
        return $"[{Id}] - {GetType().Name}";
    }

    public IReadOnlyDictionary<MarkKey, string> GetComputedMarks()
    {
        var result = marks.ToDictionary();
        
        var current = ParentOrDefault;
        while (current is not null)
        {
            foreach (var m in current.Marks)
            {
                if (!result.ContainsKey(m.Key))
                {
                    result.Add(m.Key, m.Value);
                }
            }
            
            current = current.ParentOrDefault;
        }

        return result;
    }
}