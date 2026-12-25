using ErisCore;
using ErisCore.Renderer;
using ErisLogging;
using ErisMath;
using Prion;

namespace SpoonWitch.Client;

public class SwClient: IErApp
{
    private ErText? Text;
    public void Init()
    {
        SwApp.Settings.Load();
        // load manifest
        string manPath = Path.Join(SwApp.GameDataPath, "manifest.json");
        if(!PriLoad.TryLoadJson(manPath, out var manifest, out var error))
        {
            ErLog.Error($"failed to load manifest with error: {error}");
            return;
        }
        string filepath, alias;
        int idx;
        // register fonts
        idx = 0;
        foreach (var item in manifest.Get("fonts").Values)
        {
            if(!item.TryGet("filepath", out filepath))
            {
                ErLog.Error($"missing font filepath {idx}");
                return;
            }
            if(!item.TryGet("alias", out alias))
            {
                ErLog.Error($"missing font alias{idx}");
                return;
            }
            filepath = Path.Join(SwApp.GameDataPath, filepath);
            if(!ErEngine.AssetManager.TryAddFont(filepath, alias))
            {
                ErLog.Error($"failed to add font {idx}");
                return;
            }
            idx++;
        }
        int id = ErEngine.AssetManager.FontManager.GetFontId("default");
        Text = new(id, 72, "aaaa\na  a", ErColor.Red);
    }
    public void Update(double dt)
    {
        //
    }
    public void Draw(double ft, double fp)
    {
        Text?.Draw(ErVec2.Zero);
    }
    public void Dispose()
    {
        SwApp.Settings.Save();
    }
}
