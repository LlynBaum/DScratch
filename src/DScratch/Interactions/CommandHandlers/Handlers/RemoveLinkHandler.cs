using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers.Handlers;

public class RemoveLinkHandler(IDScratchService dScratchService) : CommandBase<RemoveLinkCommand>(dScratchService)
{
    protected override void Handle(ITransaction transaction, CursorInfo cursorInfo, RemoveLinkCommand command)
    {
        if (cursorInfo.Direction is not SelectionDirection.None)
        {
            return;
        }
        
        var anchor = transaction.Document.FindNodeOrDefault(cursorInfo.AnchorNodeId);
        if (anchor is not LinkNode linkNode)
        {
            return;
        }
        
        // TODO: search left and right for the same link and replace it as well
        
        transaction.ReplaceNodeRange(linkNode.Id, linkNode.GetNextNodeId(linkNode.LastId), CopyFactory);
        transaction.AddCursorPosition(cursorInfo);
        return;
        
        DNode CopyFactory(DNode node)
        {
            if (node is not TextLeaf textLeaf)
            {
                throw new InvalidOperationException($"Can not convert '{node.GetType().Name}' to a Link, since it is not a '{nameof(TextLeaf)}'");
            }
            
            return transaction.NodeFactory.TextFrom(textLeaf);
        } 
    }
}