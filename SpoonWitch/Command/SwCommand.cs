namespace SpoonWitch.Command;

public class SwCommand
{
    public readonly string Verb;
    public readonly string Arguments;
    public readonly SwScanner Scanner;
    private SwCommand(string verb, string arguments)
    {
        Verb = verb;
        Arguments = arguments;
        Scanner = new();
        Scanner.SetSrc(Arguments);
    }
    private static readonly SwScanner _Scanner = new();
    public static bool TryParse(string src, out SwCommand command)
    {
        command = null!;
        _Scanner.SetSrc(src);
        _Scanner.Skip();
        if(!_Scanner.MatchIdent(out string verb)) return false;
        string arguments = src[_Scanner.Current..];
        command = new(verb, arguments);
        return true;
    }
    public static IEnumerable<SwCommand> Parse(string src)
    {
        _Scanner.SetSrc(src);
        while (true)
        {
            _Scanner.Skip();
            if(!_Scanner.MatchIdent(out string verb)) yield break;
            int current = _Scanner.Current;
            string arguments;
            if (_Scanner.TrySeek('\n')) arguments = src[current.._Scanner.Current];
            else arguments = src[current..];
            yield return new(verb, arguments);
        }
    }
}
