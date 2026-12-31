using DScratch.Interactions;
using DScratch.Nodes;

namespace DScratch.Transactions.Cursor;

public static class CursorResolver
{
    public static CursorInfo? ResolveCursorInfo(
        CursorTarget? anchorCursorTarget, 
        CursorTarget? focusCursorTarget,
        SelectionDirection? direction,
        DScratchDocument document)
    {
        if (anchorCursorTarget is null && focusCursorTarget is null) return null;

        if (anchorCursorTarget is null)
        {
            throw new InvalidOperationException("Got no Anchor but a Focus Target. Did you mean to pass the Focus target as the Anchor?");
        }
        
        var (anchorId, anchorOffset) = ResolveCursorTarget(anchorCursorTarget.Value, document);

        if (focusCursorTarget is null)
        {
            return new CursorInfo
            {
                Direction = SelectionDirection.None,
                AnchorId = anchorId,
                AnchorOffset = anchorOffset,
                FocusId = anchorId,
                FocusOffset = anchorOffset
            };
        }
        
        var (focusId, focusOffset) = ResolveCursorTarget(focusCursorTarget.Value, document);
        
        return new CursorInfo
        {
            Direction = direction ?? throw new ArgumentNullException(nameof(direction), "Selection Direction must be set, when focus target is given."),
            AnchorId = anchorId,
            AnchorOffset = anchorOffset,
            FocusId = focusId,
            FocusOffset = focusOffset
        };
    }

    private static (NodeId id, int offset) ResolveCursorTarget(CursorTarget target, DScratchDocument document)
    {
        var node = document.FindNode(target.NodeId);

        // Node is within a deleted Node, so we go on a tour through the document tree and find the nearest active node.
        if (!node.IsVisible)
        {
            var deletedRoot = node;
            for (var curr = node.Parent; curr is not null; curr = curr.Parent)
            {
                if (curr.IsDeleted) deletedRoot = curr;
            }
            
            return target.Edge switch
            {
                CursorEdge.Start => GetPreviousActiveTarget(deletedRoot) ?? (deletedRoot.NextActiveSibling() is { } nextActiveSibling
                    ? (nextActiveSibling.Id, 0)
                    : (deletedRoot.Parent?.Id ?? throw new InvalidOperationException("Could not find any element that is not deleted."), 0)),
                // This Exception should only be possible when the Root Element itself got deleted. If we are at that point, everything is burning anyway, because the Root Element should never be deleted.
                
                CursorEdge.End => deletedRoot.NextActiveSibling() is { } nextActiveSibling
                    ? (nextActiveSibling.Id, 0)
                    : GetPreviousActiveTarget(deletedRoot)?? (deletedRoot.Parent?.Id ?? throw new InvalidOperationException("Could not find any element that is not deleted."), 0),
                // This Exception should only be possible when the Root Element itself got deleted. If we are at that point, everything is burning anyway, because the Root Element should never be deleted.
                
                _ => throw new ArgumentOutOfRangeException(nameof(target), $"Unknown value {target.Edge} for Cursor Edge.")
            };
        }

        if (node is not TextBaseNode textNode)
        {
            if (target.Edge is CursorEdge.Start)
            {
                return (node.Id, 0);
            }

            var deepest = GetDeepestActiveNode(node);
            return (deepest.Id, deepest is TextBaseNode tn ? tn.Length : 0);
        }

        var offset = target.Edge switch
        {
            CursorEdge.Start => GraphemeHelper.CalculateOffsetBeforeGrapheme(textNode, target.NodeId.Clock - textNode.Id.Clock),
            CursorEdge.End => GraphemeHelper.CalculateOffsetAfterGrapheme(textNode, target.NodeId.Clock - textNode.Id.Clock + 1),
            _ => throw new ArgumentOutOfRangeException(nameof(target), $"Unknown value {target.Edge} for Cursor Edge.")
        };
        return (textNode.Id, offset);
    }

    private static (NodeId id, int offset)? GetPreviousActiveTarget(DNode node)
    {
        var previousActiveSibling = node.PreviousActiveSibling();
        if (previousActiveSibling is null) return null;
        var target = GetDeepestActiveNode(previousActiveSibling);

        var offset = target is TextBaseNode tn ? tn.Length : 0;
        return (target.Id, offset);
    }

    private static DNode GetDeepestActiveNode(DNode node)
    {
        for (var child = node.ActiveChildNodes.LastOrDefault(); child is not null; child = child.PreviousActiveSibling())
        {
            if (child is TextBaseNode) return child;
            var deeper = GetDeepestActiveNode(child);
            if (deeper is TextBaseNode) return deeper;
        }

        return node;
    }
}