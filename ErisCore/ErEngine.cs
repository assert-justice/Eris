using System.Diagnostics;
using ErisCore.Asset;
using ErisCore.Audio;
using ErisCore.Input;
using ErisCore.Renderer;
using ErisLogging;
using SDL3;

namespace ErisCore;

public static class ErEngine
{
    public static bool IsDebug{get; private set;}
    [Conditional("DEBUG")]
    private static void IsDebugCheck(ref bool isDebug)
    {
        isDebug = true;
    }
    private static readonly Stack<Action> DisposeStack = [];
    public static readonly ErRenderer Renderer = new();
    public static readonly ErAudioSystem AudioSystem = new();
    public static readonly ErAssetManager AssetManager = new();
    public static readonly ErInput Input = new();
    public static bool HasError{get; private set;}
    public static bool IsRunning{get; private set;} = false;
    private static double StartTime;
    public static double TimeElapsed => GetCurrentTime() - StartTime;
    public static double TickRate
    {
        get => 1/DeltaTime;
        set => DeltaTime = 1/value;
    }
    public static double DeltaTime{get; private set;} = 1 / 60.0;
    static ErEngine()
    {
        bool isDebug = false;
        IsDebugCheck(ref isDebug);
        IsDebug = isDebug;
    }
    public static void Run<T>(T app) where T: IErApp
    {
        DisposeStack.Clear();
        DisposeStack.Push(()=>ErLog.Logger.OnError -= SetError);
        HasError = false;

        List<Action> initList = [
            () => ErLog.Logger.OnError += SetError,
            Renderer.Init,
            ()=>DisposeStack.Push(Renderer.Dispose),
            AudioSystem.Init,
            ()=>DisposeStack.Push(AudioSystem.Dispose),
            AssetManager.Init,
            ()=>DisposeStack.Push(AssetManager.Dispose),
            app.Init,
            ()=>DisposeStack.Push(app.Dispose),
        ];
        foreach (var action in initList)
        {
            action();
            if(HasError) break;
        }
        if (HasError)
        {
            Dispose();
            return;
        }
        IsRunning = true;
        StartTime = GetCurrentTime();
        double lastFrameBegan = StartTime;
        double frameTime, frameTimeRemaining = 0;
        while (IsRunning)
        {
            double newTime = GetCurrentTime();
            frameTime = newTime - lastFrameBegan;
            lastFrameBegan = newTime;
            frameTimeRemaining += frameTime;
            while(frameTimeRemaining >= DeltaTime)
            {
                Input.Poll();
                app.Update(DeltaTime);
                frameTimeRemaining -= DeltaTime;
            }
            double frameProgress = frameTime > 0 ? 1 - frameTimeRemaining / frameTime : 0;
            Renderer.BeginRender();
            app.Draw(frameTime, frameProgress);
            Renderer.EndRender();
        }
        Dispose();
    }
    public static void SetError()
    {
        HasError = true;
        IsRunning = false;
    }
    public static void Quit()
    {
        IsRunning = false;
    }
    private static void Dispose()
    {
        while(DisposeStack.TryPop(out var action)) action();
    }
    private static double GetCurrentTime()
    {
        return SDL.GetPerformanceCounter() / (double)SDL.GetPerformanceFrequency();
    }
}
