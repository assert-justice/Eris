using ErisCore.Utils;

namespace ErisCore.Asset;

public class ErAssetManager
{
    internal readonly ErTextureManager TextureManager = new();
    public readonly ErFontManager FontManager = new();
    private readonly ErHasher Hasher = new();
    internal ErAssetManager(){}
    internal void Init()
    {
        // Hasher.Reset();
        // TextureManager.Init();
    }
    internal void Dispose()
    {
        TextureManager.Dispose();
        FontManager.Dispose();
    }
    public bool TryAddFont(string filepath, string alias)
    {
        return FontManager.TryAddFont(filepath, alias);
    }
    // public void AddFile(string filepath)
    // {
    //     if (!File.Exists(filepath))
    //     {
    //         // Todo: report error, cannot locate file
    //     }
    //     var ext = Path.GetExtension(filepath);
    //     if(ext is null)
    //     {
    //         // Todo: report error, cannot determine file type
    //         return;
    //     }
    //     switch (ext)
    //     {
    //         case ".png":
    //             // do texture stuff
    //             TextureManager.AddTexture(filepath);
    //             break;
    //         default:
    //             // Todo: report error, unknown extension
    //             break;
    //     }
    // }
    public int GetChecksum()
    {
        // Todo: implement this
        return 0;
    }
}
