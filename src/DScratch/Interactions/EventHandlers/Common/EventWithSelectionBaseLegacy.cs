using DScratch.Interactions.EventHandlers.Models;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Interactions.EventHandlers.Common;

public abstract class EventWithSelectionBaseLegacy(IDScratchService dScratchService) : IEditorEventHandler
{
    public TransactionResult Handle(KeyPressInfo keyPressInfo)
    {
        var transaction = dScratchService.StartTransaction();
        var targetNode = transaction.Document.FindNodeOrDefault(keyPressInfo.CursorInfo!.AnchorNodeId);
        if (targetNode is null)
        {
            throw new ArgumentException($"Node not found: {keyPressInfo.CursorInfo.AnchorId}");
        }

        DNodeSearchResult nodeSearchResult;
        if (keyPressInfo.CursorInfo.Direction is SelectionDirection.None)
        {
            if (targetNode is TextNode targetTextNode)
            {
                nodeSearchResult = HandleNoneSelection(keyPressInfo, transaction, targetTextNode);
            }
            else if (SearchTextNode(targetNode, keyPressInfo.CursorInfo) is { } textNode)
            {
                nodeSearchResult = HandleNoneSelection(keyPressInfo, transaction, textNode);
            }
            else
            {
                HandleEmptyBlock(keyPressInfo, transaction, targetNode);
                return dScratchService.Apply(transaction);
            }
        }
        else
        {
            nodeSearchResult = new DNodeSearchResult(new DNodeInfo(), new DNodeInfo());
            
            var cursorPosition = nodeSearchResult.Origin.AbsoluteOffsetIfPresent ?? 0;
            var cursorTarget = nodeSearchResult.Origin.Node ?? targetNode;
            transaction.AddCursorPosition(cursorTarget, cursorPosition);
        }
        
        OnAfterSelection(keyPressInfo, transaction, targetNode, nodeSearchResult);
        
        return dScratchService.Apply(transaction);
    }

    private static TextNode? SearchTextNode(DNode targetNode, CursorInfo cursor)
    {
        var walker = new TreeWalker<TextNode>(targetNode);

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

        return node;
    }

    protected abstract DNodeSearchResult HandleNoneSelection(KeyPressInfo keyPressInfo,
        ITransaction transaction,
        TextNode anchorTextNode);

    protected abstract void HandleEmptyBlock(
        KeyPressInfo keyPressInfo,
        ITransaction transaction,
        DNode anchorNode);

    protected virtual void OnAfterSelection(KeyPressInfo keyPressInfo,
        ITransaction transaction,
        DNode anchorNode,
        DNodeSearchResult nodeSearchResult) { }
}