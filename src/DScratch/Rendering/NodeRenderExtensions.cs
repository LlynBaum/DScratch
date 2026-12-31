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
            var parentId = node.Parent?.Id ?? NodeId.Root;
            
            return node switch
            {
                RootNode rootNode => [..rootNode.ActiveChildNodes.SelectMany(c => c.ToInsertSteps())],
                TextNode textNode => InsertTextNode(textNode, parentId),
                LinkNode linkNode => [ // TODO: render Links the new way
                    new StepDiff.InsertElementDiff(
                        ParentId: parentId.Value,
                        PreviousSiblingId: node.PreviousActiveSibling()?.Id.Value,
                        TagName: NodeHtmlLookup.GetHtmlTag(node),
                        NewNodeId: node.Id.Value, 
                        Attributes: new Dictionary<string, string> { { "href", linkNode.Href }, { "target", linkNode.Target } }),
                    node.ToMarkUpdate(),
                    ..node.ActiveChildNodes.SelectMany(c => c.ToInsertSteps())
                ],
                BlockNode blockNode =>
                [
                    new StepDiff.InsertElementDiff(parentId.Value, blockNode.PreviousActiveSibling()?.Id.Value, NodeHtmlLookup.GetHtmlTag(blockNode), blockNode.Id.Value),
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
                    TargetParentId: node.Parent!.Id.Value,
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
}
