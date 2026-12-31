using DScratch.Nodes;
using DScratch.Transactions;

namespace DScratch.Rendering;

public static class AttributeRenderExtensions
{
    extension(DNode node)
    {
        public StepDiff? ToAttributeUpdate()
        {
            return node switch
            {
                LinkNode linkNode => new StepDiff.UpdateAttributesDiff(node.Id.Value, new Dictionary<string, string>
                {
                    { "href", linkNode.Href },
                    { "target", linkNode.Target },
                }),
                _ => null,
            };
        }
    }
}