using ErisCore;
using ErisCore.Renderer;
using ErisLogging;
using ErisMath;
using Prion;
using SpoonWitch.Input;
using SpoonWitch.Ui;

namespace SpoonWitch.Client;

public class SwClient: IErApp
{
    // private ErText? Text;
    private SwMenuHolder? MenuHolder;
    public readonly SwInputProfileManager InputProfileManager = new();
    private ErTexture RenderTexture;
    private readonly SwInputDevice UiInput = new();
    public void Init()
    {
        SwApp.Settings.Load();
        if (!TryLoadManifest())
        {
            return;
        }
        if(!TryInitMenus())
        {
            return;
        }
        if (!InputProfileManager.TryLoad())
        {
            return;
        }
        if(InputProfileManager.TryGetProfile("default", out var profile))
        {
            UiInput.SetProfileAll(profile);
        }
        int texId = ErTexture.CreateRenderTexture(SwApp.INTERNAL_WIDTH, SwApp.INTERNAL_HEIGHT);
        RenderTexture = ErTexture.FromId(texId);
        // int id = ErEngine.AssetManager.FontManager.GetFontId("default");
        // Text = new(id, 72, "aaaa\na  a", ErColor.Red);
    }
    public void Update(double dt)
    {
        if(MenuHolder is not null && MenuHolder.IsVisible)
        {
            UiInput.Poll();
            if(UiInput.UiConfirmJustDown) MenuHolder.HandleInput(SwUiEvent.Confirm);
            else if(UiInput.UiCancelJustDown) MenuHolder.HandleInput(SwUiEvent.Cancel);
            else if(UiInput.UiUpJustDown && !UiInput.UiDownJustDown) MenuHolder.HandleInput(SwUiEvent.Up);
            else if(!UiInput.UiUpJustDown && UiInput.UiDownJustDown) MenuHolder.HandleInput(SwUiEvent.Down);
            else if(UiInput.UiLeftJustDown && !UiInput.UiRightJustDown) MenuHolder.HandleInput(SwUiEvent.Left);
            else if(!UiInput.UiLeftJustDown && UiInput.UiRightJustDown) MenuHolder.HandleInput(SwUiEvent.Right);
        }
    }
    public void Draw(double ft, double fp)
    {
        // Text?.Draw(ErVec2.Zero);
        ErEngine.Renderer.SetRenderTarget(RenderTexture.TextureHandle);
        ErEngine.Renderer.Clear();
        MenuHolder?.Draw();
        ErEngine.Renderer.ResetRenderTarget();
        RenderTexture.Draw(ErVec2.Zero, (ErVec2)ErEngine.Renderer.WindowSize);
    }
    public void Dispose()
    {
        SwApp.Settings.Save();
    }
    private static bool TryLoadManifest()
    {
        string manPath = Path.Join(SwApp.GameDataPath, "manifest.json");
        if(!PriLoad.TryLoadJson(manPath, out var manifest, out var error))
        {
            ErLog.Error($"failed to load manifest with error: {error}");
            return false;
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
                return false;
            }
            if(!item.TryGet("alias", out alias))
            {
                ErLog.Error($"missing font alias{idx}");
                return false;
            }
            filepath = Path.Join(SwApp.GameDataPath, filepath);
            if(!ErEngine.AssetManager.TryAddFont(filepath, alias))
            {
                ErLog.Error($"failed to add font {idx}");
                return false;
            }
            idx++;
        }
        return true;
    }
    private bool TryInitMenus()
    {
        string menuPath = Path.Join(SwApp.GameDataPath, "menus.json");
        if(!PriLoad.TryLoadJson(menuPath, out var menuData, out var error))
        {
            ErLog.Error($"failed to load menus.json with error: {error}");
            return false;
        }
        if(!SwUiNode.TryFromPrion(menuData, out var uiNode))
        {
            return false;
        }
        if(uiNode is not SwMenuHolder menuHolder)
        {
            ErLog.Error($"expected root ui node to be a menu holder, instead found {uiNode}");
            return false;
        }
        MenuHolder = menuHolder;
        return true;
    }
}
