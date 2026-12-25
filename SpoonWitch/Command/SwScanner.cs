namespace SpoonWitch.Command;

public class SwScanner
{
    public string Src{get; private set;} = string.Empty;
    public int Current{get; private set;}
    public void SetSrc(string src, int current = 0)
    {
        Src = src;
        SetCurrent(current);
    }
    public void SetCurrent(int current)
    {
        if(current < 0) current = 0;
        Current = current;
    }
    public bool AtEof()
    {
        return Current >= Src.Length;
    }
    public bool TryPeek(out char c)
    {
        c = default;
        if(AtEof()) return false;
        c = Src[Current];
        return true;
    }
    public bool TryNext(out char c)
    {
        if(!TryPeek(out c)) return false;
        Current++;
        return true;
    }
    public bool Advance()
    {
        if (!AtEof())
        {
            Current++;
            return true;
        }
        return false;
    }
    public void Skip()
    {
        while(TryPeek(out char c))
        {
            if(!char.IsWhiteSpace(c)) break;
            Current++;
        }
    }
    public void Skip(bool newline)
    {
        if (newline)
        {
            Skip();
            return;
        }
        while(TryPeek(out char c))
        {
            if(!char.IsWhiteSpace(c)) break;
            if(c == '\n') break;
            Current++;
        }
    }
    // Todo: add case insensitive option
    public bool Match(char c)
    {
        if(!TryPeek(out char ch)) return false;
        if(c != ch) return false;
        Current++;
        return true;
    }
    public bool Match(string pattern)
    {
        int start = Current;
        foreach (char c in pattern)
        {
            if(!TryNext(out char ch) || ch != c)
            {
                Current = start;
                return false;
            }
        }
        return true;
    }
    public bool MatchFirst(char[] chars)
    {
        foreach (char c in chars)
        {
            if(Match(c)) return true;
        }
        return false;
    }
    public bool MatchFirst(char[] chars, out char c)
    {
        c = default;
        foreach (char ch in chars)
        {
            if (Match(ch))
            {
                c = ch;
                return true;
            }
        }
        return false;
    }
    public bool MatchFirst(string[] strings)
    {
        foreach (string str in strings)
        {
            if(Match(str)) return true;
        }
        return false;
    }
    public bool MatchFirst(string[] strings, out string str)
    {
        str = string.Empty;
        foreach (string s in strings)
        {
            if (Match(s))
            {
                str = s;
                return true;
            }
        }
        return false;
    }
    public bool MatchEol()
    {
        if(Match('\n')) return true;
        if (Match('\r'))
        {
            Match('\n');
            return true;
        }
        return false;
    }
    public bool MatchLetter(out char ch)
    {
        int current = Current;
        if(!TryNext(out ch)) return false;
        if(char.IsAsciiLetter(ch)) return true;;
        Current = current;
        return false;
    }
    public bool MatchDigit(out char ch)
    {
        int current = Current;
        if(!TryNext(out ch)) return false;
        if(char.IsAsciiDigit(ch)) return true;
        Current = current;
        return false;
    }
    public bool MatchIdent(out string ident)
    {
        ident = string.Empty;
        int current = Current;
        if(!MatchLetter(out _) && !Match('_')) return false;
        while (!AtEof())
        {
            if(MatchLetter(out _)) continue;
            if(MatchDigit(out _)) continue;
            if(Match('_')) continue;
            break;
        }
        ident = Src[current..Current];
        return true;
    }
    public bool MatchI32(out int value)
    {
        value = default;
        if(!MatchDigit(out char ch)) return false;
        value = ch - '0';
        while(MatchDigit(out ch))
        {
            value = value * 10 + ch - '0';
        }
        return true;
    }
    public bool TrySeek(char ch)
    {
        int current = Current;
        while (true)
        {
            if(Match(ch)) return true;
            if(!Advance()) break;
        }
        Current = current;
        return false;
    }
}
