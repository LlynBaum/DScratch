namespace DScratch.Nodes.NodeTypes;

public abstract class BlockNode(NodeId id, NodeId? origin, NodeId? rightOrigin, List<DNode>? childNodes = null) 
    : DNode(id, origin, rightOrigin)
{
    private readonly List<DNode> allChildNodes = childNodes ?? [];
    
    public IReadOnlyList<DNode> ChildNodes => allChildNodes;
    
    public IEnumerable<DNode> ActiveChildNodes => allChildNodes.Where(c => !c.IsDeleted);

    public DNode? FirstChild => allChildNodes.FirstOrDefault();

    public DNode? LastChild => allChildNodes.LastOrDefault();
    
    internal void RemoveChild(DNode node)
    {
        var index = allChildNodes.FindIndex(n => n.Id == node.Id);
        allChildNodes.RemoveAt(index);
    }
    
    public void InsertAt(int index, DNode node)
    {
        ClaimChild(node, this);
        allChildNodes.Insert(index, node);
    }

    internal void InsertChild(DNode node)
    {
        ClaimChild(node, this);

        var originIdx = node.Origin is not null ? allChildNodes.FindIndex(n => n.LastId == node.Origin) : -1;
        var rightOriginIdx = node.RightOrigin is not null ? allChildNodes.FindIndex(n => n.Id == node.RightOrigin) : allChildNodes.Count;

        if (rightOriginIdx == -1)
        {
            // RightOrigin was moved, so we treat it like RightOrigin is null
            rightOriginIdx = allChildNodes.Count;
        }

        var index = originIdx + 1;
        while (index < rightOriginIdx)
        {
            var currentNode = allChildNodes[index];
            var currentOriginIdx = currentNode.Origin is not null ? allChildNodes.FindIndex(n => n.LastId == currentNode.Origin) : -1;

            if (currentOriginIdx < originIdx)
            {
                allChildNodes.Insert(index, node);
                return;
            }
            
            if (currentOriginIdx == originIdx)
            {
                if (node.Id.IsBefore(currentNode.Id))
                {
                    allChildNodes.Insert(index, node);
                    return;
                }
            }
            
            index++;
        }
        
        allChildNodes.Insert(index, node);
    }
    
    public void ReplaceChild(DNode node, DNode newNode)
    {
        var index = allChildNodes.FindIndex(n => n.Id == node.Id);
        allChildNodes[index] = newNode;
        ClaimChild(newNode, this);
    }

    public void ClaimChildNodes()
    {
        foreach (var childNode in ChildNodes)
        {
            ClaimChild(childNode, this);
        }
    }
}