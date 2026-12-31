using DScratch.Nodes;

namespace DScratch.Transactions;

public static class CleanUpHelper
{
    public static bool CanMergeWithPrevious(TextNode node, out TextNode origin) // TODO: use TextBaseNode and check links having same values
    {
        if (node.PreviousSibling() is not TextNode previousTextNode)
        {
            origin = null!;
            return false;
        }
        
        origin = previousTextNode;
        return previousTextNode.IsDeleted == node.IsDeleted
               && previousTextNode.LastId == node.Origin
               && node.RightOrigin == previousTextNode.RightOrigin
               && previousTextNode.LastId.IsContinuesTo(node.Id)
               && previousTextNode.Marks.SequenceEqual(node.Marks); // TODO: key only comparer
    }
    
    public static bool CanMergeWithNext(TextNode node, out TextNode rightOrigin)
    {
        if (node.NextSibling() is not TextNode nextTextNode)
        {
            rightOrigin = null!;
            return false;
        }
        
        rightOrigin = nextTextNode;
        return nextTextNode.IsDeleted == node.IsDeleted 
               && node.LastId == nextTextNode.Origin
               && node.RightOrigin == nextTextNode.RightOrigin
               && node.LastId.IsContinuesTo(nextTextNode.Id)
               && nextTextNode.Marks.SequenceEqual(node.Marks);
    }
}