using DScratch.Interactions;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Transactions.Cursor;

internal static class CursorInfoHelper
{
    public static (CursorTarget? anchor, CursorTarget? focus, SelectionDirection? direction) ConvertToCursorTargets(CursorInfo cursorInfo, DScratchDocument document)
    {
        var anchor = document.FindNode(cursorInfo.AnchorNodeId);

        if (cursorInfo.Direction is SelectionDirection.None)
        {
            return (anchor: ToTarget(anchor, cursorInfo.AnchorOffset, true), focus: null, direction: null);
        }
        
        var focus = document.FindNode(cursorInfo.FocusNodeId);

        // Prefer After on the left end and Before on the right end so deletion shrinks the selection
        var isForward = cursorInfo.Direction is SelectionDirection.Forward;
        return (
            anchor: ToTarget(anchor, cursorInfo.AnchorOffset, isForward),
            focus: ToTarget(focus, cursorInfo.FocusOffset, !isForward),
            direction: cursorInfo.Direction);

        static CursorTarget ToTarget(DNode node, int offset, bool preferAfter)
        {
            if (node is not TextLeaf textLeaf)
            {
                return CursorTarget.StartOf(node.Id);
            }

            if (preferAfter)
            {
                // -1 -> CursorEdge.Start does NodeId.Clock + 1, we revert this here with -1, because we only want to have the Edge.Start for the case when node is deleted but not actually change the NodeId itself
                return offset > 0
                    ? CursorTarget.After(new NodeId(node.Id.Client, node.Id.Clock + offset - 1))
                    : CursorTarget.Before(textLeaf.Id);
            }
            
            return offset < textLeaf.Length
                ? CursorTarget.Before(new NodeId(textLeaf.Id.Client, textLeaf.Id.Clock + offset))
                : CursorTarget.After(textLeaf.LastId);
        }
    }
}