using ErisLogging;
using ErisMath;
using SDL3;

namespace ErisCore.Renderer;

public class ErRenderer
{
    public nint Handle{get; private set;}
    private nint Window = 0;
    public string WindowName{get; private set;} = "Eris Engine";
    public ErVec2I WindowSize{get; private set;} = new(800, 600);
    private bool _IsFullscreen = true;
    public bool IsFullscreen => _IsFullscreen;
    public ErVec2 ViewportSize{get; set;}
    public ErVec2 ViewportPosition{get; set;}
    private ErColor ClearColor = ErColor.Black;
    internal ErRenderer(){}
    private readonly Stack<Action> CleanupStack = new();
    public void SetFullscreen(bool isFullscreen)
    {
        if(isFullscreen == IsFullscreen) return;
        _IsFullscreen = isFullscreen;
        // if window is not yet initialized we're done for now
        if(Window == 0) return;
        SDL.SetWindowFullscreen(Window, isFullscreen);
        SDL.GetWindowSize(Window, out int w, out int h);
        WindowSize = new(w,h);
    }
    internal void Init()
    {
        if (!SDL.Init(SDL.InitFlags.Video | SDL.InitFlags.Gamepad))
        {
            ErLog.Error($"SDL could not initialize: {SDL.GetError()}");
            return;
        }
        CleanupStack.Push(SDL.Quit);
        SDL.WindowFlags windowFlags = 0;
        if(IsFullscreen) windowFlags |= SDL.WindowFlags.Fullscreen;
        if (!SDL.CreateWindowAndRenderer(WindowName, WindowSize.X, WindowSize.Y, windowFlags, out Window, out var renderer))
        {
            ErLog.Error($"Error creating window and rendering: {SDL.GetError()}");
            return;
        }
        SDL.GetWindowSize(Window, out int w, out int h);
        WindowSize = new(w,h);
        CleanupStack.Push(() =>
        {
            SDL.DestroyWindow(Window);
            SDL.DestroyRenderer(Handle);
            Window = 0;
            Handle = 0;
        });
        SDL.HideCursor();
        if (!TTF.Init())
        {
            ErLog.Error($"Error initializing font renderer: {SDL.GetError()}");
            return;
        }
        CleanupStack.Push(TTF.Quit);
        Handle = renderer;
        SDL.SetRenderVSync(Handle, 1);
        SDL.SetDefaultTextureScaleMode(Handle, SDL.ScaleMode.Nearest);
        SDL.SetRenderDrawBlendMode(Handle, SDL.BlendMode.Blend);
    }
    internal void Dispose()
    {
        while(CleanupStack.TryPop(out Action? action)) action();
    }
    internal void BeginRender()
    {
        Clear();
    }
    internal void EndRender()
    {
        SDL.RenderPresent(Handle);
    }
    public void Clear()
    {
        SDL.SetRenderDrawColor(Handle, ClearColor.R, ClearColor.G, ClearColor.B, ClearColor.A);
        SDL.RenderClear(Handle);
    }
    public void SetRenderTarget(nint target = 0)
    {
        if(target == 0) ResetRenderTarget();
        else
        {
            SDL.SetRenderTarget(Handle, target);
            SDL.GetTextureSize(target, out float w, out float h);
            ViewportSize = new(w,h);
            ViewportPosition = ErVec2.Zero;
        }
    }
    public void ResetRenderTarget()
    {
        SDL.SetRenderTarget(Handle, 0);
        ViewportSize = (ErVec2)WindowSize;
        ViewportPosition = ErVec2.Zero;
    }
}
