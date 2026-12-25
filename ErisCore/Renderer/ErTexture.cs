using ErisMath;
using SDL3;

namespace ErisCore.Renderer;

public readonly struct ErTexture
{
    public readonly int TextureId;
    public readonly nint TextureHandle;
    public readonly int PaletteId = -1;
    public readonly ErVec2I Size;
    public ErTexture(){}
    internal ErTexture(int textureId, nint textureHandle, ErVec2I size, int paletteId = -1)
    {
        TextureId = textureId; TextureHandle = textureHandle; Size = size; PaletteId = paletteId;
    }
    public void Draw(ErVec2 position)
    {
        DrawHandle(TextureHandle, position);
    }
    public void Draw(ErVec2 position, ErVec2 size)
    {
        DrawHandle(TextureHandle, new ErRect2(position, size));
    }
    public static ErTexture FromId(int textureId, int paletteId = -1)
    {
        if(paletteId < 0) return ErEngine.AssetManager.TextureManager.GetTexture(textureId);
        else return ErEngine.AssetManager.TextureManager.GetTexture(textureId, paletteId);
    }
    public static int CreateRenderTexture(int width, int height)
    {
        if(ErEngine.Renderer is null) throw new Exception("Renderer not initialized");
        nint handle = SDL.CreateTexture(ErEngine.Renderer.Handle, SDL.PixelFormat.RGBA8888, SDL.TextureAccess.Target, width, height);
        return ErEngine.AssetManager.TextureManager.AddTextureHandle(handle);
    }
    internal static void DrawHandle(nint textureHandle, ErVec2 position)
    {
        SDL.GetTextureSize(textureHandle, out float w, out float h);
        ErVec2 size = new(w,h);
        ErRect2 destRect = new(position - ErEngine.Renderer.ViewportPosition, size);
        ErRect2 srcRect = new(ErVec2.Zero, size);
        SDL.RenderTexture(ErEngine.Renderer.Handle, textureHandle, srcRect.ToSdlRect(), destRect.ToSdlRect());
    }
    internal static void DrawHandle(nint textureHandle, ErRect2 rect)
    {
        SDL.GetTextureSize(textureHandle, out float w, out float h);
        ErVec2 texSize = new(w,h);
        ErRect2 destRect = new(rect.Position - ErEngine.Renderer.ViewportPosition, rect.Size);
        ErRect2 srcRect = new(ErVec2.Zero, texSize);
        SDL.RenderTexture(ErEngine.Renderer.Handle, textureHandle, srcRect.ToSdlRect(), destRect.ToSdlRect());
    }
}
