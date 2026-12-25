namespace ErisData;

/// <summary>
/// Class <c>ErSnapshot</c>
/// </summary>
public class ErSnapshot
{
    public readonly ErBuffer Buffer;
    public ErBlock? First{get; private set;} = null;
    public ErBlock? Last{get; private set;} = null;
    // private readonly Queue<(int start, int length)> Gaps = [];
    public ErSnapshot()
    {
        Buffer = new();
    }
    public ErSnapshot(ErBuffer buffer)
    {
        Buffer = buffer;
        // Todo: do memory stuff
        foreach (var block in Scan())
        {
            //
        }
    }
    public IEnumerable<ErBlock> Scan()
    {
        ErBlock block = new(this, 0);
        First = block;
        yield return block;
        // detect loops?
        while(block.Next != 0)
        {
            block = new(this, block.Next);
            yield return block;
        }
        Last = block;
    }
    public ErBlock New(ErBuffer buffer)
    {
        int start = Buffer.Count;
        Last?.Next = start;
        Buffer.SetBytes(start + ErBlock.MetaSize, buffer);
        ErBlock block = new(this, start, buffer.Count);
        return block;
    }
    // private int Allocate(int length)
    // {
    //     // Todo: figure out how to reuse memory
    //     int start = Buffer.Count;
    //     Buffer.Extend(length);
    //     return start;
    // }
}
