using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Transactions;

namespace DScratch.Rendering;

internal static class NodeRenderExtensions
{
    extension(DNode node)
    {
        public StepDiff[] ToInsertSteps()
        {
            return node switch
            {
                RootNode rootNode => [..rootNode.ActiveChildNodes.SelectMany(c => c.ToInsertSteps())],
                TextNode textNode => InsertTextNode(textNode, node.Parent.Id),
                LinkNode linkNode => InsertLinkNode(linkNode, node.Parent.Id),
                BlockNode blockNode =>
                [
                    new StepDiff.InsertElementDiff(node.Parent.Id.Value, blockNode.PreviousActiveSibling()?.Id.Value, NodeHtmlLookup.GetHtmlTag(blockNode), blockNode.Id.Value),
                    blockNode.ToMarkUpdate(),
                    ..blockNode.ActiveChildNodes.SelectMany(c => c.ToInsertSteps())
                ],
                _ => throw new ArgumentException("Node type is not an element, text or char node.")
            };
        }

        public StepDiff? ToDeleteSteps()
        {
            return node switch
            {
                RootNode => null,
                _ => new StepDiff.DeleteElementDiff(node.Id.Value)
            };
        }
        
        public StepDiff? ToMoveStep()
        {
            return node switch
            {
                RootNode => null,
                _ => new StepDiff.MoveDiff(
                    TargetNodeId: node.Id.Value,
                    TargetParentId: node.Parent.Id.Value,
                    PreviousSiblingId: node.PreviousActiveSibling()?.Id.Value)
            };
        }
    }

    private static StepDiff[] InsertTextNode(TextNode textNode, NodeId parentId)
    {
        return [
            new StepDiff.InsertElementDiff(
                ParentId: parentId.Value,
                PreviousSiblingId: textNode.PreviousActiveSibling()?.Id.Value,
                TagName: NodeHtmlLookup.GetHtmlTag(textNode),
                NewNodeId: textNode.Id.Value),
            new StepDiff.InsertTextDiff(
                ParentId: textNode.Id.Value,
                Offset: 0,
                Text: textNode.TextContent),
            textNode.ToMarkUpdate(),
        ];
    }
    
    private static StepDiff[] InsertLinkNode(LinkNode linkNode, NodeId parentId)
    {
        List<StepDiff> result = [
            new StepDiff.InsertElementDiff(
                ParentId: parentId.Value,
                PreviousSiblingId: linkNode.PreviousActiveSibling()?.Id.Value,
                TagName: NodeHtmlLookup.GetHtmlTag(linkNode),
                NewNodeId: linkNode.Id.Value),
            new StepDiff.InsertTextDiff(
                ParentId: linkNode.Id.Value,
                Offset: 0,
                Text: linkNode.TextContent),
            linkNode.ToMarkUpdate()
        ];

        if (linkNode.ToAttributeUpdate() is { } step)
        {
            result.Add(step);
        }

        return [.. result];
    }
}
