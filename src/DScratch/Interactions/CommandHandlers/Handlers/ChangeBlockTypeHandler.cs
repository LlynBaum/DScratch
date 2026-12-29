using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers.Handlers;

public class ChangeBlockTypeHandler(IDScratchService dScratchService) : CommandBase<ChangeBlockTypeCommand>(dScratchService)
{
    protected override void Handle(ITransaction transaction, CursorInfo cursorInfo, ChangeBlockTypeCommand command)
    {
        var selectedNodes = GetSelectedNodes(transaction.Document, cursorInfo);
        if (!selectedNodes.Any())
        {
            throw new ArgumentException($"No nodes found for anchor {cursorInfo.AnchorId} and focus {cursorInfo.FocusId}");
        }

        var factory = GetFactory();
        foreach (var selectedNode in selectedNodes)
        {
            transaction.ReplaceNode(selectedNode, factory);
        }

        transaction.AddCursorPosition(cursorInfo);
        return;
        
        Func<DNode, DNode> GetFactory()
        {
            return command.TargetBlockNodeType switch
            {
                BlockNodeType.Paragraph => transaction.NodeFactory.ParagraphFrom,
                BlockNodeType.Heading1 => n => transaction.NodeFactory.HeadingFrom(n ,HeadingLevel.Level1),
                BlockNodeType.Heading2 => n => transaction.NodeFactory.HeadingFrom(n ,HeadingLevel.Level2),
                BlockNodeType.Heading3 => n => transaction.NodeFactory.HeadingFrom(n ,HeadingLevel.Level3),
                BlockNodeType.Heading4 => n => transaction.NodeFactory.HeadingFrom(n ,HeadingLevel.Level4),
                BlockNodeType.Heading5 => n => transaction.NodeFactory.HeadingFrom(n ,HeadingLevel.Level5),
                BlockNodeType.Heading6 => n => transaction.NodeFactory.HeadingFrom(n ,HeadingLevel.Level6),
                _ => throw new ArgumentOutOfRangeException(nameof(command.TargetBlockNodeType))
            };
        }
    }

    private static IReadOnlyList<DNode> GetSelectedNodes(DScratchDocument document, CursorInfo cursorInfo)
    {
        if (cursorInfo.Direction is SelectionDirection.None)
        {
            var node = document.FindNode(cursorInfo.AnchorNodeId).GetNearestBlock()
                       ?? throw new ArgumentException($"Node {cursorInfo.AnchorId} is not in a Block.");
            return [node];
        }
        
        var (originId, rightOriginId) = cursorInfo.GetConvertedNodeIds();
        
        var origin = document.FindNode(originId).GetNearestBlock();
        var rightOrigin = document.FindNode(rightOriginId).GetNearestBlock();
        
        if (origin is null || rightOrigin is null)
        {
            throw new ArgumentException($"Node with given id not found: {cursorInfo.AnchorId} or {cursorInfo.FocusId}");
        }

        if (origin.Parent?.Id != rightOrigin.Parent?.Id)
        {
            throw new ArgumentException($"Nodes {cursorInfo.AnchorId} and {cursorInfo.FocusId} do not share the same parent.");
        }

        List<DNode> result = [];
        var current = origin;

        while (current is not null && current.Id != rightOrigin.Id)
        {
            result.Add(current);
            current = current.NextSibling();
        }

        if (current is not null) result.Add(current);
        return current is not null 
            ? result 
            : throw new ArgumentException($"Nodes {cursorInfo.AnchorId} and {cursorInfo.FocusId} do not share the same parent.");
    }
}