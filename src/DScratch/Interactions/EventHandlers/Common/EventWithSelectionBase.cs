using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Interactions.EventHandlers.Common;

internal abstract class EventWithSelectionBase(IDScratchService dScratchService) : IEditorEventHandler
{
    protected EventHandlerContext Context = null!;

    protected abstract void HandleEvent(KeyPressInfo keyPressInfo, ITransaction transaction);
    
    public TransactionResult Handle(KeyPressInfo keyPressInfo)
    {
        Context = new EventHandlerContext();
        var transaction = dScratchService.StartTransaction();
        var targetNode = transaction.Document.FindNodeOrDefault(keyPressInfo.CursorInfo!.AnchorNodeId);
        if (targetNode is null)
        {
            throw new ArgumentException($"Node not found: {keyPressInfo.CursorInfo.AnchorId}");
        }

        if (keyPressInfo.CursorInfo.Direction is SelectionDirection.None)
        {
            if (targetNode is TextBaseNode targetTextNode)
            {
                if (keyPressInfo.CursorInfo.FocusOffset > 0)
                {
                    var anchorId = new NodeId(
                        client: targetTextNode.Id.Client,
                        clock: targetTextNode.Id.Clock + keyPressInfo.CursorInfo.FocusOffset - 1);
                    Context.SetAnchors(targetTextNode, anchorId);
                }
                else
                {
                    var previousNode = targetTextNode.PreviousSibling();
                    if (previousNode is not null)
                    {
                        Context.SetAnchors(previousNode, previousNode.LastId);
                    }
                    else
                    {
                        Context.SetRightAnchor(targetTextNode);
                    }
                }
            }
            else if (SearchTextNode(targetNode, keyPressInfo.CursorInfo) is { Node: not null } result)
            {
                if (keyPressInfo.CursorInfo.FocusOffset > 0)
                {
                    var anchorId = new NodeId(
                        client: result.Node.Id.Client, 
                        clock: result.Node.Id.Clock + keyPressInfo.CursorInfo.FocusOffset - result.Offset);
                    Context.SetAnchors(result.Node, anchorId);
                }
                else
                {
                    Context.SetRightAnchor(result.Node);
                }
            }
            else
            {
                // In case FirstChild is null, we need to set the parent manually
                Context.SetCustomParent(targetNode);
                Context.SetRightAnchor(targetNode.FirstChild);
            }
        }
        else
        {
            DeleteSelection.Handle(keyPressInfo.CursorInfo, transaction, Context);
        }
        
        HandleEvent(keyPressInfo, transaction);
        return dScratchService.Apply(transaction);
    }

    private static (TextBaseNode? Node, int Offset) SearchTextNode(DNode targetNode, CursorInfo cursor)
    {
        var walker = new TreeWalker<TextBaseNode>(targetNode);

        var node = walker.NextNode();
        var offset = 0;
        while (walker.Node is not null)
        {
            if (walker.Node.TextContent.Length + offset >= cursor.AnchorOffset)
            {
                node = walker.Node;
                break;
            }

            offset += walker.Node.TextContent.Length;
            walker.NextNode();
        }

        return (node, offset);
    }
}