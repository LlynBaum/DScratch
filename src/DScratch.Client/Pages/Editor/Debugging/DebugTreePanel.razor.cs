using DScratch.Client.Services;
using DScratch.Marks;
using DScratch.Nodes;
using DScratch.Nodes.NodeTypes;

namespace DScratch.Client.Pages.Editor.Debugging;

public partial class DebugTreePanel(IEditorDebugService debugService, IDScratchService dScratchService) : IDisposable
{
    private List<TreeNodeViewModel> treeNodes = [];
    private readonly HashSet<string> toggledMarkNodeIds = [];
    private bool showAllMarks;

    private int MarkedNodeCount => treeNodes.Count(n => n.Marks.Count > 0);

    private bool AreAllMarksExpanded => showAllMarks
        ? toggledMarkNodeIds.Count == 0
        : MarkedNodeCount > 0 && treeNodes.Where(n => n.Marks.Count > 0).All(n => IsMarksExpanded(n.Id));
    
    protected override void OnInitialized()
    {
        debugService.DocumentChanged += OnDocumentChanged;
        debugService.DebugModeChanged += OnDebugModeChanged;
        UpdateTreeNodes();
    }

    private void OnDocumentChanged()
    {
        InvokeAsync(() =>
        {
            UpdateTreeNodes();
            StateHasChanged();
        });
    }

    private void OnDebugModeChanged()
    {
        InvokeAsync(StateHasChanged);
    }

    private void UpdateTreeNodes()
    {
        var doc = dScratchService.Document;
        treeNodes = BuildTreeNodes(doc.Root);

        var markedIds = treeNodes
            .Where(n => n.Marks.Count > 0)
            .Select(n => n.Id)
            .ToHashSet();
        toggledMarkNodeIds.IntersectWith(markedIds);
    }

    private bool IsMarksExpanded(string nodeId) => showAllMarks != toggledMarkNodeIds.Contains(nodeId);

    private void ToggleNodeMarks(string nodeId)
    {
        if (!toggledMarkNodeIds.Add(nodeId))
        {
            toggledMarkNodeIds.Remove(nodeId);
        }
    }

    private void ToggleAllMarks()
    {
        showAllMarks = !AreAllMarksExpanded;
        toggledMarkNodeIds.Clear();
    }

    private static string FormatMarksTooltip(IReadOnlyList<KeyValuePair<MarkKey, string>> marks)
    {
        return string.Join(", ", marks.Select(m => $"{m.Key}: {m.Value}"));
    }

    internal static List<TreeNodeViewModel> BuildTreeNodes(DNode root)
    {
        var list = new List<TreeNodeViewModel>();
        var indent = 0;
        
        var current = root;
        var visited = new HashSet<DNode>();
        
        while (current is not null && !visited.Contains(current))
        {
            visited.Add(current);
            
            var text = current is TextLeaf tl ? tl.TextContent : "";
            var href = current is LinkNode ln ? ln.Href : null;
            list.Add(new TreeNodeViewModel
            {
                Id = current.Id.Value,
                Type = current.GetType().Name,
                Indent = indent,
                IsDeleted = current.IsDeleted,
                OriginId = current.Origin?.Value ?? "null",
                RightOriginId = current.RightOrigin?.Value ?? "null",
                TextContent = text,
                Href = href,
                Marks = current.Marks.OrderBy(m => m.Key).ToList()
            });
            
            if (current is BlockNode { ChildNodes.Count: > 0 } blockNode)
            {
                indent += 1;
                current = blockNode.ChildNodes[0];
            }
            else
            {
                var node = current;
                while (node is not null)
                {
                    var nextNode = node.NextSibling();
                    if (nextNode is not null)
                    {
                        current = nextNode;
                        break;
                    }
                    indent -= 1;
                    node = node.ParentOrDefault;
                }
                if (node is null)
                {
                    current = null;
                }
            }
        }
        return list;
    }

    public void Dispose()
    {
        debugService.DocumentChanged -= OnDocumentChanged;
        debugService.DebugModeChanged -= OnDebugModeChanged;
    }
}

public class TreeNodeViewModel
{
    public string Id { get; set; } = "";
    public string Type { get; set; } = "";
    public int Indent { get; set; }
    public bool IsDeleted { get; set; }
    public string OriginId { get; set; } = "";
    public string RightOriginId { get; set; } = "";
    public string TextContent { get; set; } = "";
    public string? Href { get; set; }
    public IReadOnlyList<KeyValuePair<MarkKey, string>> Marks { get; set; } = [];
}
