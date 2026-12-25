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
    public static ErTexture FromId(int textureId, int paletteId = -1)
    {
        if(paletteId < 0) return ErEngine.AssetManager.TextureManager.GetTexture(textureId);
        else return ErEngine.AssetManager.TextureManager.GetTexture(textureId, paletteId);
    }
    internal static void DrawHandle(nint textureHandle, ErVec2 position)
    {
        SDL.GetTextureSize(textureHandle, out float w, out float h);
        ErVec2 size = new(w,h);
        ErRect2 destRect = new(position, size);
        ErRect2 srcRect = new(ErVec2.Zero, size);
        SDL.RenderTexture(ErEngine.Renderer.Handle, textureHandle, srcRect.ToSdlRect(), destRect.ToSdlRect());
    }
}
