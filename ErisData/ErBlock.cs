namespace ErisData;

public readonly struct ErBlock
{
    public readonly ErSnapshot Snapshot;
    public readonly int Head;
    public int Size => Snapshot.Buffer.GetInt(Head);
    internal int Next
    {
        get => Snapshot.Buffer.GetInt(Head + sizeof(int));
        set => Snapshot.Buffer.SetInt(Head + sizeof(int), value);
    }
    public const int MetaSize = sizeof(int) * 2;
    internal ErBlock(ErSnapshot snapshot, int head)
    {
        Snapshot = snapshot;
        Head = head;
    }
    internal ErBlock(ErSnapshot snapshot, int head, int size)
    {
        Snapshot = snapshot;
        Head = head;
        Snapshot.Buffer.SetInt(Head, size);
        Next = 0;
    }
    public int ReadI32(int offset)
    {
        // Todo: add bounds checking?
        return Snapshot.Buffer.GetInt(Head + MetaSize + offset);
    }
}
