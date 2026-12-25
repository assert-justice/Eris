using Prion.Node;

namespace PrionScript;

public class PsParser
{
    private readonly PsScanner Scanner = new();
    // public bool HasError{get; private set;}
    public IEnumerable<(string verb, List<PriNode> args)> Parse(string src)
    {
        Scanner.SetSrc(src);
        // HasError = false;
        while (true)
        {
            Scanner.Skip();
            if(Scanner.AtEof()) yield break;
            if(!Scanner.MatchIdent(out string verb)) throw new("unexpected symbol");
            List<PriNode> args = [];
            while(MatchArg(out PriNode arg)) args.Add(arg);
            Scanner.Skip();
            Scanner.Match(';'); // match end of statement, allow for multiple statements
            yield return (verb, args);
        }
    }
    private bool MatchArg(out PriNode arg)
    {
        arg = PriNull.Null;
        Scanner.Skip();
        if(Scanner.MatchIdent(out string ident))
        {
            arg = new PriString(ident);
            return true;
        }
        if(MatchNumber(out arg)) return true;
        return false;
    }
    private bool MatchNumber(out PriNode number)
    {
        number = PriNull.Null;
        int current = Scanner.Current;
        bool neg = Scanner.Match('-');
        if(neg) Scanner.Skip();
        if(!Scanner.MatchI32(out int num))
        {
            Scanner.SetCurrent(current);
            return false;
        }
        if (!Scanner.Match('.'))
        {
            number = new PriNumber(num);
            return true;
        }
        double d = 0;
        double mul = 0.1;
        // while(Scanner.MatchDigit(out char ch) || Scanner.Match('-', out ch))
        while(true)
        {
            if(Scanner.MatchDigit(out char ch))
            {
                d += mul * (ch - '0');
                mul *= 0.1;
            }
            else if (Scanner.Match('_')){}
            else break;
        }
        if (Scanner.Match('.'))
        {
            throw new("extra decimal in number literal");
        }
        if(mul == 0.1)
        {
            // todo: report error, no digits after decimal
            throw new("no digits after decimal");
        }
        number = new PriNumber(num + d);
        return true;
    }
}
