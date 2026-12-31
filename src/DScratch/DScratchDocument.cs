using DScratch.Nodes;

namespace DScratch;

public class DScratchDocument
{
    private readonly CrdtLookupTable nodeLookup = new CrdtLookupTable();
    
    public RootNode Root { get; }

    internal DScratchDocument(NodeId initId)
    {
        var paragraph = new ParagraphNode(initId, null, null);
        
        Root = new RootNode();
        Root.InsertChild(paragraph);
        
        AddNode(Root);
        AddNode(paragraph);
    }
    
    internal DScratchDocument(RootNode root)
    {
        Root = root;
        AddNode(Root);
    }
    
    public DNode FindNode(NodeId nodeId) => FindNodeOrDefault(nodeId) 
                                            ?? throw new ArgumentException($"Node with ID '{nodeId}' does not exist in document.");
    
    public DNode? FindNodeOrDefault(NodeId nodeId) => nodeLookup.LookUp(nodeId);

    internal void AddNode(DNode node) => nodeLookup.Add(node);
    
    internal void RemoveNode(DNode node) => nodeLookup.Remove(node);
}