using System.Diagnostics;

namespace ErisLogging;

public class ErLog
{
    public static ErLog Logger{get; set;} = new();
    public static void Log(string message)
    {
        Write("LOG", message, Logger.LogMode);
    }
    public static void Warn(string message)
    {
        Write("WARNING", message, Logger.WarnMode);
    }
    public static void Error(string message)
    {
        Write("ERROR", message, Logger.ErrorMode);
        Logger.OnError?.Invoke();
    }
    public static void Throw(string message)
    {
        Error(message);
        throw new(message);
    }
    private static void Write(string prefix, string message, TraceMode traceMode)
    {
        Console.Write(prefix);
        StackTrace stackTrace;
        StackFrame frame;
        int lineNumber, colNumber;
        string filename;
        switch (traceMode)
        {
            case TraceMode.None:
                Console.Write(": ");
                Console.WriteLine(message);
                break;
            case TraceMode.Local:
                stackTrace = new(true);
                frame = stackTrace.GetFrame(2)!;
                lineNumber = frame.GetFileLineNumber();
                filename = Path.GetRelativePath(Directory.GetCurrentDirectory(), frame.GetFileName()!);
                colNumber = frame.GetFileColumnNumber();
                Console.Write($"({filename} {lineNumber}, {colNumber}): ");
                Console.WriteLine(message);
                break;
            case TraceMode.Full:
                stackTrace = new(true);
                Console.Write(": ");
                Console.WriteLine(message);
                for (int idx = 2; idx < stackTrace.FrameCount; idx++)
                {
                    frame = stackTrace.GetFrame(idx)!;
                    lineNumber = frame.GetFileLineNumber();
                    filename = Path.GetRelativePath(Directory.GetCurrentDirectory(), frame.GetFileName()!);
                    colNumber = frame.GetFileColumnNumber();
                    Console.Write($"in {filename} on line {lineNumber}, column {colNumber}");
                    if(idx < stackTrace.FrameCount - 1) Console.WriteLine();
                }
                break;
            default:
                break;
        }
    }
    // public static void Begin(){}
    // public static void Add(params object?[] objects){}
    // public static void Commit(){}
    // public static void CommitWarning(){}
    // public static void CommitError(){}
    // public string DefaultSep = "";
    // public string DefaultEol = "\n";
    public enum TraceMode
    {
        None,
        Local,
        Full,
    }
    public TraceMode LogMode = TraceMode.Local;
    public TraceMode WarnMode = TraceMode.Full;
    public TraceMode ErrorMode = TraceMode.Full;
    public event Action? OnError;
    // public Action? OnError = null;
    // private readonly Stack<object?> LogBuffer = [];
    // private static void Write(object? obj)
    // {
    //     if(obj is null) Console.Write("null");
    //     else Console.Write(obj); 
    // }
    // private void Flush()
    // {
    //     foreach(var obj in LogBuffer)
    //     {
    //         Write(obj);
    //     }
    //     // if(LogBuffer.Count == 0) return;
    //     // Write(LogBuffer[0]);
    //     // for(int idx = 1; idx < LogBuffer.Count; idx++)
    //     // {
    //     //     Write(LogBuffer[idx]);
    //     // }
    // }
    // private void FlushLine()
    // {
    //     LogBuffer.TryPop(out _); // remove sep

    //     Flush();
    //     Write(DefaultEol);
    // }
}
