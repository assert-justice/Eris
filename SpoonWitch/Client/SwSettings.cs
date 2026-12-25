using ErisCore;
using ErisLogging;
using Prion;
using Prion.Node;
using Prion.Parser;

namespace SpoonWitch.Client;

public class SwSettings
{
    public bool IsFullscreen = true;
    public double VolumeMain = 1;
    public double VolumeSfx = 1;
    public double VolumeMusic = 1;
    public double VolumeVoice = 1;
    public double GameplayDamageDealt = 1;
    public double GameplayDamageReceived = 1;
    public double GameplayGameSpeed = 1;
    public bool DebugShowColliders = false;
    private PriNode Settings = PriNull.Null;
    private static string SettingPath => Path.Join(SwApp.UserDataPath, "settings.json");
    private static PriNode Read()
    {
        if(!File.Exists(SettingPath)) return PriNull.Null;
        if(!PriLoad.TryLoadJson(SettingPath, out var settings, out var error))
        {
            ErLog.Error($"failed to read settings with error: {error}");
        }
        // string src;
        // try
        // {
        //     src = File.ReadAllText(SettingPath);
        // }
        // catch
        // {
        //     ErLog.Warn($"unable to read settings at path {SettingPath}");
        //     return PriNull.Null;
        // }
        // if(!PriParser.Parser.TryParse(src, out var settings))
        // {
        //     ErLog.Warn($"unable to parse settings at path {SettingPath}");
        //     return PriNull.Null;
        // }
        return settings;
    }
    public void PreLoad()
    {
        Settings = Read();
        // Load window settings before anything else
        if(Settings.Get("window").TryGet("is_fullscreen", out bool b)) IsFullscreen = b;
    }
    public void Load()
    {
        double d;
        if(Settings.TryGet("volume", out PriDict volume))
        {
            if(volume.TryGet("main", out d)) VolumeMain = d;
            if(volume.TryGet("sfx", out d)) VolumeSfx = d;
            if(volume.TryGet("music", out d)) VolumeMusic = d;
            if(volume.TryGet("voice", out d)) VolumeVoice = d;
        }
        if(Settings.TryGet("gameplay", out PriDict gameplay))
        {
            if(gameplay.TryGet("damage_dealt", out d)) GameplayDamageDealt = d;
            if(gameplay.TryGet("damage_received", out d)) GameplayDamageReceived = d;
            if(gameplay.TryGet("game_speed", out d)) GameplayGameSpeed = d;
        }
    }
    public void Save()
    {
        if(ErEngine.IsDebug) return;
        PriDict window = [];
        window.TrySet("is_fullscreen", IsFullscreen);
        PriDict volume = [];
        volume.TrySet("main", VolumeMain);
        volume.TrySet("sfx", VolumeSfx);
        volume.TrySet("music", VolumeMusic);
        volume.TrySet("voice", VolumeVoice);
        PriDict gameplay = [];
        gameplay.TrySet("damage_dealt", GameplayDamageDealt);
        gameplay.TrySet("damage_received", GameplayDamageReceived);
        gameplay.TrySet("game_speed", GameplayGameSpeed);
        PriDict settings = new(){
            {"window", window},
            {"volume", volume},
            {"gameplay", gameplay},
        };
        try
        {
            File.WriteAllText(SettingPath, PriJsonConverter.PrionToJson(settings).ToJsonString());
        }
        catch
        {
            ErLog.Warn($"failed to save settings to path {SettingPath}");
        }
    }
    public bool GetBool(string path)
    {
        switch (path)
        {
            case "window/is_fullscreen":
                return IsFullscreen;
            default:
                ErLog.Warn($"tried to get unknown bool setting {path}");
                break;
        }
        return false;
    }
    public void SetBool(string path, bool b)
    {
        switch (path)
        {
            case "window/is_fullscreen":
                IsFullscreen = b;
                break;
            default:
                ErLog.Warn($"tried to set unknown bool setting {path}");
                break;
        }
    }
    public double GetF64(string path)
    {
        switch (path)
        {
            case "volume/main":
                return VolumeMain;
            case "volume/sfx":
                return VolumeSfx;
            case "volume/music":
                return VolumeMusic;
            case "volume/voice":
                return VolumeVoice;
            case "gameplay/damage_dealt":
                return GameplayDamageDealt;
            case "gameplay/damage_received":
                return GameplayDamageReceived;
            case "gameplay/game_speed":
                return GameplayGameSpeed;
            default:
                ErLog.Warn($"tried to get unknown f64 setting {path}");
                break;
        }
        return 0;
    }
    public void SetF64(string path, double d)
    {
        switch (path)
        {
            case "volume/main":
                VolumeMain = d;
                break;
            case "volume/sfx":
                VolumeSfx = d;
                break;
            case "volume/music":
                VolumeMusic = d;
                break;
            case "volume/voice":
                VolumeVoice = d;
                break;
            case "gameplay/damage_dealt":
                GameplayDamageDealt = d;
                break;
            case "gameplay/damage_received":
                GameplayDamageReceived = d;
                break;
            case "gameplay/game_speed":
                GameplayGameSpeed = d;
                break;
            default:
                ErLog.Warn($"tried to get unknown f64 setting {path}");
                break;
        }
    }
}
