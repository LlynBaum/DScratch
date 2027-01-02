using System.Diagnostics.CodeAnalysis;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Transactions;

public static class CleanUpHelper
{
    public static bool CanMergeWithPrevious(TextLeaf node, [NotNullWhen(true)] out TextLeaf? origin)
    {
        if (node.PreviousSibling() is not TextLeaf previousNode)
        {
            origin = null;
            return false;
        }
        
        if (node.GetType() != previousNode.GetType())
        {
            origin = null;
            return false;
        }

        if (node is LinkNode linkNode && !linkNode.IsSameLink((LinkNode)previousNode))
        {
            origin = null;
            return false;
        }
        
        origin = previousNode;
        return previousNode.IsDeleted == node.IsDeleted
               && previousNode.LastId == node.Origin
               && node.RightOrigin == previousNode.RightOrigin
               && previousNode.LastId.IsContinuesTo(node.Id)
               && previousNode.Marks.SequenceEqual(node.Marks, MarkEqualityComparer.Instance); // TODO: fix warning
    }
    
    public static bool CanMergeWithNext(TextLeaf node, [NotNullWhen(true)] out TextLeaf? rightOrigin)
    {
        if (node.NextSibling() is not TextLeaf nextNode)
        {
            rightOrigin = null;
            return false;
        }

        if (node.GetType() != nextNode.GetType())
        {
            rightOrigin = null;
            return false;
        }
        
        if (node is LinkNode linkNode && !linkNode.IsSameLink((LinkNode)nextNode))
        {
            rightOrigin = null;
            return false;
        }
        
        rightOrigin = nextNode;
        return nextNode.IsDeleted == node.IsDeleted 
               && node.LastId == nextNode.Origin
               && node.RightOrigin == nextNode.RightOrigin
               && node.LastId.IsContinuesTo(nextNode.Id)
               && nextNode.Marks.SequenceEqual(node.Marks, MarkEqualityComparer.Instance);
    }
}