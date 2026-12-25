namespace ErisData;

/// <summary>
/// Class <c>ErBuffer<\c> is a list of bytes with associated methods for reading, writing, and appending bytes
/// </summary>
public class ErBuffer
{
    private byte[] Data = new byte[32];
    private const int TempLength = 8; 
    private readonly byte[] Temp = new byte[TempLength];
    public int Capacity => Data.Length;
    public int Count{get; private set;}
    public const int GrowthFactor = 2; 
    // private bool IsInBounds(int head)
    // {
    //     return head >= 0 && head < Count;
    // }
    public ErBuffer(){}
    public byte GetByte(int head)
    {
        if(head < 0 || head >= Data.Length) return 0;
        return Data[head];
    }
    public int GetInt(int head)
    {
        return BitConverter.ToInt32(Temp, GetBytes(head, sizeof(int)));
    }
    public void SetInt(int head, int val)
    {
        SetBytes(head, BitConverter.GetBytes(val));
    }
    // public void Extend(int length)
    // {
    //     if(Count + length < Capacity)
    //     {
    //         int cap = Capacity;
    //         while(Count + length < cap) cap *= GrowthFactor;
    //         Array.Resize(ref Data, cap);
    //     }
    //     Count += length;
    // }
    public void SetBytes(int head, byte[] bytes)
    {
        MakeRoom(head, bytes.Length);
        for (int i = 0; i < bytes.Length; i++)
        {
            Data[head + i] = bytes[i];
        }
    }
    public void SetBytes(int head, ErBuffer buffer)
    {
        SetBytes(head, buffer.Data);
    }
    // public void Extend(ErBuffer buffer)
    // {
    //     int start = Count;
    //     Extend(buffer.Count);
    // }
    private void MakeRoom(int head, int length)
    {
        if(head + length > Capacity)
        {
            int cap = Capacity;
            while(head + length > cap) cap *= GrowthFactor;
            Array.Resize(ref Data, cap);
        }
    }
    private int GetBytes(int head, int length)
    {
        int start = TempLength - length;
        int len = length - start;
        for(int idx = 0; idx < len; idx++)
        {
            Temp[idx + start] = GetByte(head + idx);
        }
        return start;
    }
    // private bool IsOob(int head, in byte[] bytes, int? length = null, int start = 0)
    // {
    //     if(Oob(head, 0, Count)) return false;
    //     if(Oob(start, 0, bytes.Length)) return false;
    //     int len = length ?? bytes.Length;
    //     if(len < 0) return false;
    //     if(Oob(head+len, 0, Count)) return false;
    //     if(Oob(start+len, 0, bytes.Length)) return false;
    //     return true;
    // }
    // private static bool Oob(int idx, int start, int length)
    // {
    //     return idx < start || idx >= length;
    // }
    // public byte ReadByte(int head)
    // {
    //     if(IsInBounds(head)) return Data[head];
    //     else return 0;
    // }
    // public byte ReadSeekByte(ref int head)
    // {
    //     if(!IsInBounds(head)) return 0;
    //     byte val = Data[head];
    //     head++;
    //     return val;
    // }
    // public void WriteByte(int head, byte val)
    // {
    //     if(IsInBounds(head)) Data[head] = val;
    // }
    // public void WriteSeekByte(ref int head, byte val)
    // {
    //     if (IsInBounds(head))
    //     {
    //         Data[head] = val;
    //         head++;
    //     }
    // }
    // public int AddByte(byte val)
    // {
    //     Data.Add(val);
    //     return Count;
    // }
    // public bool ReadBytes(int head, in byte[] bytes, int start = 0)
    // {
    //     return ReadBytes(head, in bytes, start, bytes.Length);
    // }
    // public bool ReadBytes(int head, in byte[] bytes, int start, int length)
    // {
    //     for(int idx = start; idx < length; idx++)
    //     {
    //         bytes[idx] = Data[head + idx];
    //     }
    //     return true;
    // }
    // public bool ReadSeekBytes(ref int head, in byte[] bytes, int? length, int start)
    // {
    //     if(IsOob(head, bytes, length, start)) return false;
    //     int len = length ?? bytes.Length;
    //     for(int idx = start; idx < len; idx++)
    //     {
    //         bytes[idx] = Data[head + idx];
    //     }
    //     head += len;
    //     return true;
    // }
    // public bool WriteBytes(int head, in byte[] bytes, int? length = null, int start = 0)
    // {
    //     if(IsOob(head, bytes, length, start)) return false;
    //     int len = length ?? bytes.Length;
    //     for(int idx = start; idx < len; idx++)
    //     {
    //         Data[head + idx] = bytes[idx];
    //     }
    //     return true;
    // }
    // public bool WriteSeekBytes(ref int head, in byte[] bytes, int? length = null, int start = 0)
    // {
    //     if(IsOob(head, bytes, length, start)) return false;
    //     int len = length ?? bytes.Length;
    //     for(int idx = start; idx < len; idx++)
    //     {
    //         Data[head + idx] = bytes[idx];
    //     }
    //     head += len;
    //     return true;
    // }
    // public int AddBytes(in byte[] bytes, int? length = null, int start = 0)
    // {
    //     // if(Oob(start, 0, bytes.Length)) return false;
    //     int len = length ?? bytes.Length;
    //     // if(len < 0) return false;
    //     // if(Oob(start+len, 0, bytes.Length)) return false;
    //     for(int idx = start; idx < len; idx++)
    //     {
    //         Data.Add(bytes[idx]);
    //     }
    //     return Count;
    //     // return true;
    // }
}
