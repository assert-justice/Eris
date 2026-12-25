using ErisMath;
using SDL3;

namespace ErisCore.Renderer;

public class ErText
{
    private int _FontId;
    public int FontId
    {
        get => _FontId;
        set
        {
            if(_FontId == value) return;
            _FontId = value;
            GetFontSizeId();
            Recalculate();
        }
    }
    private float _FontSize;
    public float FontSize
    {
        get => _FontSize;
        set
        {
            if(_FontSize == value) return;
            _FontSize = value;
            GetFontSizeId();
            Recalculate();
        }
    }
    private int FontSizeId;
    private string _Text;
    public string Text
    {
        get => _Text;
        set
        {
            if(_Text == value) return;
            _Text = value;
            Recalculate();
        }
    }
    private ErColor _Color = ErColor.Black;
    public ErColor Color
    {
        get => _Color;
        set
        {
            if(_Color == value) return;
            _Color = value;
            Recalculate();
        }
    }
    private ErVec2 EmSize;
    private double W,H;
    public ErVec2 Size => new(W,H);
    private readonly List<(nint,ErVec2)> DrawList = [];
    public ErText(int fontId, float size, string text = "", ErColor? color = null)
    {
        _FontId = fontId;
        _FontSize = size;
        _Text = text;
        if(color is not null) _Color = color.Value;
        GetFontSizeId();
        Recalculate();
    }
    public void Draw(ErVec2 position)
    {
        foreach (var (texHandle, off) in DrawList)
        {
            var pos = (position + off).Floor();
            ErTexture.DrawHandle(texHandle, pos);
        }
    }
    // Todo: add AsTexture method to save text as a reuseable texture
    protected virtual void TexMatch(ref int charIdx, ref ErVec2 position)
    {
        double x = position.X;
        double y = position.Y;
        char ch = Text[charIdx];
        double w = EmSize.X;
        double h = EmSize.Y;
        H = h;
        charIdx++;
        if(ch == '\n')
        {
            position = new(0, y + h);
            H += h;
            return;
        }
        if(ErEngine.AssetManager.FontManager.TryGetGlyphHandle(out nint handle, FontSizeId, ch, Color))
        {
            SDL.GetTextureSize(handle, out float wf, out _);
            w = wf;
        }
        else handle = 0;
        DrawList.Add((handle, position));
        x += w;
        if(x > W) W = x;
        position = new(x,y);
    }
    private void GetFontSizeId()
    {
        FontSizeId = ErEngine.AssetManager.FontManager.GetFontSizeId(FontId, FontSize);
        EmSize = ErEngine.AssetManager.FontManager.GetEmSize(FontSizeId);
    }
    private void Recalculate()
    {
        DrawList.Clear();
        W = H = 0;
        ErVec2 position = ErVec2.Zero;
        int charIdx = 0;
        while(charIdx < Text.Length)
        {
            TexMatch(ref charIdx, ref position);
        }
        // GlyphIds = new int[Text.Length];
        // for (int idx = 0; idx < GlyphIds.Length; idx++)
        // {
        //     char ch = Text[idx];
        //     int glyphId = ErEngine.AssetManager.FontManager.GetGlyphId(FontSizeId, ch, Color);
        //     GlyphIds[idx] = glyphId;
        // }
    }
}
