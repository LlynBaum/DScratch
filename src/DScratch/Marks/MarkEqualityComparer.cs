
namespace DScratch.Marks;

public class MarkEqualityComparer : IEqualityComparer<KeyValuePair<MarkKey, string>>
{
    public static readonly MarkEqualityComparer Instance = new MarkEqualityComparer();
    
    public bool Equals(KeyValuePair<MarkKey, string> x, KeyValuePair<MarkKey, string> y)
    {
        return x.Key == y.Key && x.Value == y.Value;
    }

    public int GetHashCode(KeyValuePair<MarkKey, string> obj)
    {
        return HashCode.Combine((int)obj.Key, obj.Value);
    }
}