namespace ErisCore.Utils;

public class ErKeyLookup<TKey, TValue> where TKey: IEquatable<TKey>
{
    public int Count => Lookup.Count;
    public IEnumerable<TValue> Values => Lookup;
    private readonly List<TValue> Lookup = [];
    private readonly Dictionary<TKey, int> KeyLookup = [];
    public bool TryAdd(TKey key, TValue value, out int id)
    {
        id = Lookup.Count;
        if(!KeyLookup.TryAdd(key, id)) return false;
        Lookup.Add(value);
        return true;
    }
    public TValue Get(int id)
    {
        return Lookup[id];
    }
    public int GetId(TKey key)
    {
        if(KeyLookup.TryGetValue(key, out int id)) return id;
        return -1;
    }
    public bool TryGetId(TKey key, out int id)
    {
        id = GetId(key);
        return id >= 0;
    }
    public bool ContainsKey(TKey key)
    {
        return KeyLookup.ContainsKey(key);
    }
    public void Clear()
    {
        Lookup.Clear();
        KeyLookup.Clear();
    }
}
