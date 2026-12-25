namespace PrionScript;

public readonly struct PsId: IEquatable<PsId>
{
    public readonly int Id;
    public readonly int Gen;
    internal PsId(int id, int gen)
    {
        Id = id;
        Gen = gen;
    }
    public bool Equals(PsId other)
    {
        throw new NotImplementedException();
    }
    public override bool Equals(object? obj)
    {
        return obj is PsId id && Equals(id);
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Id, Gen);
    }

    public static bool operator ==(PsId left, PsId right)
    {
        return left.Equals(right);
    }

    public static bool operator !=(PsId left, PsId right)
    {
        return !(left == right);
    }
}
