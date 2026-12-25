using System.Runtime.InteropServices;
using ErisCore.Renderer;
using ErisCore.Utils;
using ErisLogging;
using ErisMath;
using SDL3;

namespace ErisCore.Asset;

public class ErFontManager
{
    private readonly ErKeyLookup<string, string> FontPathLookup = new();
    private readonly ErKeyLookup<(int id, float size), FontData> FontLookup = new();
    // private readonly Dictionary<(int fontId, float size), nint> FontLookup = [];
    // private readonly ErKeyLookup<(int fontSizeId, char c, ErColor color), nint> GlyphLookup = new();
    private readonly Dictionary<(int fontSizeId, char c, ErColor color), nint> GlyphLookup = [];
    private readonly struct FontData
    {
        public nint Handle{get; init;}
        public ErVec2 EmSize{get; init;}
    }
    internal bool TryAddFont(string filepath, string alias)
    {
        if (!File.Exists(filepath))
        {
            ErLog.Error($"font path '{filepath}' is not a file");
            return false;
        }
        if (FontPathLookup.ContainsKey(alias))
        {
            ErLog.Error($"a font with alias '{alias}' already exists");
            return false;
        }
        nint testFont = TTF.OpenFont(filepath, 12);
        if(testFont == 0)
        {
            ErLog.Error($"the font file at path '{filepath}' cannot be opened");
            return false;
        }
        TTF.CloseFont(testFont);
        FontPathLookup.TryAdd(alias, filepath, out _);
        return true;
    }
    public int GetFontId(string alias)
    {
        return FontPathLookup.GetId(alias);
    }
    public int GetFontSizeId(int fontId, float size)
    {
        if(FontLookup.TryGetId((fontId, size), out int id)) return id;
        nint fontHandle = TTF.OpenFont(FontPathLookup.Get(fontId), size);
        nint surfaceHandle = TTF.RenderGlyphSolid(fontHandle, 'M', ErColor.Black.ToSdlColor());
        var surface = Marshal.PtrToStructure<SDL.Surface>(surfaceHandle);
        FontData fontData = new()
        {
            Handle = fontHandle,
            EmSize = new(surface.Width, surface.Height),
        };
        SDL.DestroySurface(surfaceHandle);
        FontLookup.TryAdd((fontId,size), fontData, out id);
        return id;
        // return FontLookup.GetId((fontId, size));
        // if(FontLookup.TryGetValue((fontId, size), out nint handle)) return handle;

    }
    public ErVec2 GetEmSize(int fontSizeId)
    {
        return FontLookup.Get(fontSizeId).EmSize;
    }
    internal bool TryGetGlyphHandle(out nint handle, int fontSizeId, char ch, ErColor color)
    {
        var key = (fontSizeId, ch, color);
        if(GlyphLookup.TryGetValue(key, out handle)) return true;
        nint fontHandle = FontLookup.Get(fontSizeId).Handle;
        if(fontHandle < 0) return false;
        if(!TTF.FontHasGlyph(fontHandle, ch)) return false;
        nint surfaceHandle = TTF.RenderGlyphSolid(fontHandle, ch, color.ToSdlColor());
        handle = SDL.CreateTextureFromSurface(ErEngine.Renderer.Handle, surfaceHandle);
        GlyphLookup.Add(key, handle);
        SDL.DestroySurface(surfaceHandle);
        return true;
    }
    // internal int GetGlyphId(int fontSizeId, char c, ErColor color)
    // {
        // if(GlyphLookup.TryGetId((fontSizeId, c, color), out int id)) return id;
        // if(GlyphLookup.TryGetId((fontId, c, size, color), out int glyphId)) return glyphId;
        // int glyphId = GlyphLookup.GetId((fontId, c, size, color));
        // if(glyphId >= 0) return glyphId;

    // }
    internal void Dispose()
    {
        foreach (var fontData in FontLookup.Values)
        {
            TTF.CloseFont(fontData.Handle);
        }
        FontPathLookup.Clear();
        FontLookup.Clear();
        foreach (var texHandle in GlyphLookup.Values)
        {
            SDL.DestroyTexture(texHandle);
        }
        GlyphLookup.Clear();
    }
}
