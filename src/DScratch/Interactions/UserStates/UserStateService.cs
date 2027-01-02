using System.Collections.Frozen;
using DScratch.Marks;
using DScratch.Nodes;

namespace DScratch.Interactions.UserStates;

public class UserStateService : IUserStateService
{
    private DNode? selectedNode;
    private readonly Dictionary<MarkKey, string> pendingMarks = new Dictionary<MarkKey, string>();

    public IReadOnlyDictionary<MarkKey, string> ActiveMarks => selectedNode?.GetComputedMarks() 
                                                               ?? FrozenDictionary<MarkKey, string>.Empty;
    
    public IReadOnlyDictionary<MarkKey, string> PendingMarks => pendingMarks;
    
    public event Action? OnStateChange;

    public void AddPendingMark(MarkKey key, string value)
    {
        pendingMarks[key] = value;
    }

    public string? GetMarkValue(MarkKey key)
    {
        return pendingMarks.TryGetValue(key, out var pendingMark) 
            ? pendingMark 
            : ActiveMarks.GetValueOrDefault(key);
    }

    public IReadOnlyDictionary<MarkKey, string> PopPending()      
    {                                       
        var result = pendingMarks.ToDictionary();
        pendingMarks.Clear();
        return result;
    }

    public void UpdateState(DNode? node)
    {
        if (node == selectedNode)
        {
            return;
        }
        
        pendingMarks.Clear();
        selectedNode = node;
        OnStateChange?.Invoke();
    }
}