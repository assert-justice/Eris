namespace ErisCore.Utils;

public class ErLookup<T> where T: IEquatable<T>
{
    private readonly List<T> Entries = [];
    private readonly Dictionary<T,int> Lookup = [];
    public void Clear()
    {
        Entries.Clear();
        Lookup.Clear();
    }
    public T Get(int idx)
    {
        return Entries[idx];
    }
    public bool TryAdd(T value, out int id)
    {
        id = Entries.Count;
        if(!Lookup.TryAdd(value, id)) return false;
        Entries.Add(value);
        return true;
    }
    /// <summary>
    /// The <c>GetId</c> method returns the id associated with a value or -1 if it does not exist.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public int GetId(T value)
    {
        if(Lookup.TryGetValue(value, out int id)) return id;
        return -1;
    }
}
