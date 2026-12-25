using ErisCore.Renderer;
using ErisCore.Utils;
using ErisLogging;
using SDL3;

namespace ErisCore.Asset;

internal class ErTextureManager
{
    public readonly ErLookup<(nint texHandle, nint surfHandle)> TextureLookup = new();
    // private readonly Dictionary<string, int> TexturePaths = [];
    public readonly ErLookup<nint> PaletteLookup = new();
    // private readonly Dictionary<(int texId, int palId), nint> TexPalettes = [];
    private readonly List<List<nint>> TexPalettes = [];
    // public void Init(){}
    public void Dispose(){}
    public void AddPalette(string filepath){}
    public void AddTexture(string filepath)
    {
        // todo: have it figure out palette stuff too
        nint surfHandle = SDL.LoadSurface(filepath);
        if(surfHandle == 0)
        {
            ErLog.Error($"failed to load texture at path '{filepath}'");
            return;
        }
        nint texHandle = SDL.CreateTextureFromSurface(ErEngine.Renderer.Handle, surfHandle);
        if(texHandle == 0)
        {
            ErLog.Error($"failed to init texture at path '{filepath}'");
            return;
        }
        TextureLookup.TryAdd((texHandle, surfHandle), out _);
    }
    public int AddTextureHandle(nint textureHandle)
    {
        TextureLookup.TryAdd((textureHandle, -1), out int id);
        return id;
    }
    public ErTexture GetTexture(int textureId)
    {
        var (texHandle, _) = TextureLookup.Get(textureId);
        SDL.GetTextureSize(texHandle, out float w, out float h);
        return new(textureId, texHandle, new((int)w, (int)h));
    }
    private bool TryGetTexPal(out nint textureHandle, int textureId, int paletteId)
    {
        textureHandle = default;
        if(textureId >= TexPalettes.Count) return false;
        if(paletteId >= TexPalettes[textureId].Count) return false;
        textureHandle = TexPalettes[textureId][paletteId];
        return true;
    }
    private void AddTexPal(int textureId, int paletteId, nint textureHandle)
    {
        while(textureId < TexPalettes.Count - 1) TexPalettes.Add([]);
        var list = TexPalettes[textureId];
        while(paletteId < list.Count - 1) list.Add(0);
        list[paletteId] = textureHandle;
    }
    public ErTexture GetTexture(int textureId, int paletteId)
    {
        if(!TryGetTexPal(out nint texHandle, textureId, paletteId))
        // if(!TexPalettes.TryGetValue((textureId, paletteId), out nint texHandle))
        {
            var (_, surfHandle) = TextureLookup.Get(textureId);
            nint palHandle = PaletteLookup.Get(paletteId);
            nint oldPal = SDL.GetSurfacePalette(surfHandle);
            SDL.SetSurfacePalette(surfHandle, palHandle);
            texHandle = SDL.CreateTextureFromSurface(ErEngine.Renderer.Handle, surfHandle);
            AddTexPal(textureId, paletteId, texHandle);
            // TexPalettes.Add((textureId, paletteId), texHandle);
            SDL.SetSurfacePalette(surfHandle, oldPal);
        }
        SDL.GetTextureSize(texHandle, out float w, out float h);
        return new(textureId, texHandle, new((int)w, (int)h), paletteId);
    }
}
