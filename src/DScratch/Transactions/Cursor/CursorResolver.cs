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
                CursorEdge.Start => deletedRoot.PreviousActiveSibling() is { } previousActiveSibling 
                    ? (previousActiveSibling.Id, (int)(previousActiveSibling.LastId.Clock - previousActiveSibling.Id.Clock)) // TODO: look for the nearest TextNode there, and select it.
                    : deletedRoot.NextActiveSibling() is { } nextActiveSibling
                        ? (nextActiveSibling.Id, 0)
                        : (deletedRoot.Parent?.Id ?? throw new InvalidOperationException("Could not find any element that is not deleted."), 0),
                // This Exception should only be possible when the Root Element itself got deleted. If we are at that point, everything is burning anyway, because the Root Element should never be deleted.
                
                CursorEdge.End => deletedRoot.NextActiveSibling() is { } nextActiveSibling
                    ? (nextActiveSibling.Id, 0)
                    : deletedRoot.PreviousActiveSibling() is { } previousActiveSibling 
                        ? (previousActiveSibling.Id, (int)(previousActiveSibling.LastId.Clock - previousActiveSibling.Id.Clock))
                        : (deletedRoot.Parent?.Id ?? throw new InvalidOperationException("Could not find any element that is not deleted."), 0),
                // This Exception should only be possible when the Root Element itself got deleted. If we are at that point, everything is burning anyway, because the Root Element should never be deleted.
                
                _ => throw new ArgumentOutOfRangeException(nameof(target), $"Unknown value {target.Edge} for Cursor Edge.")
            };
        }

        var offset = target.Edge switch
        {
            _ when node is not TextNode => 0,
            CursorEdge.Start => (int)(target.NodeId.Clock - node.Id.Clock),
            CursorEdge.End => (int)(target.NodeId.Clock - node.Id.Clock + 1),
            _ => throw new ArgumentOutOfRangeException(nameof(target), $"Unknown value {target.Edge} for Cursor Edge.")
        };

        return (node.Id, offset);
    }
}