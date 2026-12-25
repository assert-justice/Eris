using System.Text;

namespace ErisCore.Utils;

public class ErHasher
{
    public uint Hash{get; private set;}
    public ErHasher()
    {
        Reset();
    }
    public void Reset()
    {
        Hash = 2166136261u;
    }
    public void U8(byte b)
    {
        Hash ^= b;
        Hash *= 16777619;
    }
    public void U8s(byte[] bytes)
    {
        foreach (var b in bytes)
        {
            U8(b);
        }
    }
    public void I32(int i)
    {
        U8s(BitConverter.GetBytes(i));
    }
    public void Str(string str)
    {
        U8s(Encoding.UTF8.GetBytes(str));
    }
}
