using Prion.Node;

namespace PrionScript;

public class PsVm
{
    // private readonly PsLookup<string, Action<PsVm>> FnLookup = new();  
    private readonly Dictionary<string, Action<PsVm>> FnLookup = [];
    private readonly Stack<PriNode> NodeStack = [];
    private readonly PsParser Parser = new();
    public bool TryAddFn(string name, Action<PsVm> fn)
    {
        return FnLookup.TryAdd(name, fn);
    }
    public bool TryExec(string src)
    {
        foreach(var (verb, args) in Parser.Parse(src))
        {
            if(!FnLookup.TryGetValue(verb, out var fn))
            {
                // log warning
                return false;
            }
            args.Reverse();
            foreach (var arg in args)
            {
                NodeStack.Push(arg);
            }
            fn(this);
        }
        return true;
    }
    public void Clear()
    {
        NodeStack.Clear();
    }
    public void Reset()
    {
        Clear();
        FnLookup.Clear();
    }
    public bool TryPop(out PriNode node)
    {
        return NodeStack.TryPop(out node!);
    }
    public bool TryPop<T>(out T value)
    {
        value = default!;
        if(!NodeStack.TryPeek(out var val)) return false;
        if(!val.TryAs(out value)) return false;
        NodeStack.Pop();
        return true;
    }
}
