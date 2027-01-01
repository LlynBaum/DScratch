using DScratch.Interactions.CommandHandlers.Commands;
using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Interactions.CommandHandlers.Handlers;

public class ChangeBlockTypeHandler(IDScratchService dScratchService) : CommandBase<ChangeBlockTypeCommand>(dScratchService)
{
    protected override void Handle(ITransaction transaction, CursorInfo cursorInfo, ChangeBlockTypeCommand command)
    {
        var selectionContext = NodeSelectionContext.Create(cursorInfo, transaction.Document);

        var startBlock = selectionContext.StartNodeParentBlock;
        var endBlock = selectionContext.EndNodeParentBlock.NextSibling();
        
        transaction.ReplaceNodeRange(startBlock.Id, endBlock?.Id, GetFactory());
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
                _ => throw new ArgumentOutOfRangeException(nameof(command), $"Block Type {command.TargetBlockNodeType} is not supported.")
            };
        }
    }
}