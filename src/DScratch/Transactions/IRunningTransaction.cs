using DScratch.Nodes;

namespace DScratch.Transactions;

public interface IRunningTransaction
{
    DScratchDocument Document { get; }
    
    INodeFactory NodeFactory { get; }
    
    void NotifyNodeChange(DNode node);
}