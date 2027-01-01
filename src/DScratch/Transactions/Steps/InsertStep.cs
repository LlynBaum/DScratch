using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;
using DScratch.Rendering;
using DScratch.Transactions.Steps.Helpers;

namespace DScratch.Transactions.Steps;

internal class InsertStep(DNode node, BlockNode parent) : IStep
{
    public IReadOnlyList<StepDiff?> Execute(IRunningTransaction transaction, DScratchDocument document)
    {
        var splitSteps = EnsureOriginExists(transaction, document);
        parent.InsertChild(node);
        transaction.NotifyNodeChange(node);
        document.AddNode(node);
        return [..splitSteps, ..node.ToInsertSteps()];
    }

    private List<StepDiff?> EnsureOriginExists(IRunningTransaction transaction, DScratchDocument document)
    {
        if (!node.Origin.HasValue && !node.RightOrigin.HasValue)
        {
            return [];
        }

        List<StepDiff?> stepDiffs = [];

        if (node.Origin.HasValue)
        {
            var originNode = document.FindNode(node.Origin.Value);
            if (originNode.Parent != parent)
            {
                throw new InvalidOperationException($"Origin {originNode.Id} has Parent {originNode.Parent?.Id} but expected {parent.Id}");
            }
            
            if (originNode.LastId != node.Origin && originNode is TextLeaf textLeaf)
            {
                var offset = (int)(node.Origin.Value.Clock - textLeaf.Id.Clock + 1);
                if (textLeaf.Length != offset)
                {
                    var splitNode = textLeaf.Split(offset);
                    if (splitNode is not null)
                    {
                        stepDiffs.AddRange(SplitTextHelper.GenerateSplitSteps(transaction, document, textLeaf, splitNode, offset));
                    }
                }
            }
        }
        
        if (node.RightOrigin.HasValue)
        {
            var rightOriginNode = document.FindNode(node.RightOrigin.Value);
            if (rightOriginNode.Parent != parent)
            {
                throw new InvalidOperationException($"Right Origin {rightOriginNode.Id} has Parent {rightOriginNode.Parent?.Id} but expected {parent.Id}");
            }
            
            if (rightOriginNode.Id != node.RightOrigin && rightOriginNode is TextLeaf textLeaf)
            {
                var offset = (int)(node.RightOrigin.Value.Clock - textLeaf.Id.Clock);
                if (textLeaf.Length != offset)
                {
                    var splitNode = textLeaf.Split(offset);
                    if (splitNode is not null)
                    {
                        stepDiffs.AddRange(SplitTextHelper.GenerateSplitSteps(transaction, document, textLeaf, splitNode, offset));
                    }
                }
            }
        }
        
        return stepDiffs;
    }

    public IReadOnlyList<StepDiff> Revert(DScratchDocument document)
    {
        throw new NotImplementedException();
    }
}