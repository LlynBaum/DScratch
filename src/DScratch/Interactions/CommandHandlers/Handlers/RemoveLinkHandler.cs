using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Nodes;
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
        var linkNode = FindLinkNode(anchor); // TODO: Link Nodes can now be fragmented, so we have to check left and right for them as well
        if (linkNode is null)
        {
            return;
        }
        
        transaction.MoveRange(linkNode.FirstChild?.Id, null, linkNode.Parent!, linkNode.PreviousSibling()?.LastId);
        transaction.Delete(linkNode.Id);
        transaction.AddCursorPosition(cursorInfo);
    }

    private static LinkNode? FindLinkNode(DNode? node)
    {
        return node switch
        {
            null => null,
            LinkNode linkNode => linkNode,
            _ => FindLinkNode(node.Parent)
        };
    }
}