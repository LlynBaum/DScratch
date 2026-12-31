using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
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
            if (targetNode is TextLeaf textLeaf)
            {
                if (keyPressInfo.CursorInfo.FocusOffset > 0)
                {
                    var anchorId = new NodeId(
                        client: textLeaf.Id.Client,
                        clock: textLeaf.Id.Clock + keyPressInfo.CursorInfo.FocusOffset - 1);
                    Context.SetAnchors(textLeaf, anchorId);
                }
                else
                {
                    var previousNode = textLeaf.PreviousSibling();
                    if (previousNode is not null)
                    {
                        Context.SetAnchors(previousNode, previousNode.LastId);
                    }
                    else
                    {
                        Context.SetRightAnchor(textLeaf);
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
                if (targetNode is BlockNode blockNode)
                {
                    Context.SetCustomParent(blockNode);
                    Context.SetRightAnchor(blockNode.FirstChild);
                }
                else
                {
                    throw new InvalidOperationException($"Anchor Node {targetNode.Id} what not a 'TextLeaf' nor 'BlockNode'.");
                }
            }
        }
        else
        {
            DeleteSelection.Handle(keyPressInfo.CursorInfo, transaction, Context);
        }
        
        HandleEvent(keyPressInfo, transaction);
        return dScratchService.Apply(transaction);
    }

    private static (TextLeaf? Node, int Offset) SearchTextNode(DNode targetNode, CursorInfo cursor)
    {
        var walker = new TreeWalker<TextLeaf>(targetNode);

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