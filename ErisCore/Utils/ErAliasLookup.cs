namespace ErisCore.Utils;

public class ErAliasLookup<T>
{
    public int Count => Lookup.Count;
    private readonly List<T> Lookup = [];
    private readonly Dictionary<string,int> AliasLookup = [];
    public bool TryAdd(string alias, T value, out int id)
    {
        id = Lookup.Count;
        if(!AliasLookup.TryAdd(alias, id)) return false;
        Lookup.Add(value);
        return true;
    }
    public T Get(int id)
    {
        return Lookup[id];
    }
    public int GetId(string alias)
    {
        if(AliasLookup.TryGetValue(alias, out int id)) return id;
        return -1;
    }
    public void Clear()
    {
        Lookup.Clear();
        AliasLookup.Clear();
    }
}
