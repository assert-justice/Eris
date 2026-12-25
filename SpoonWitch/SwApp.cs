using ErisCore;
using ErisLogging;
using PrionScript;
using SpoonWitch.Client;

namespace SpoonWitch;

public static class SwApp
{
    public static readonly string UserDataPath = Path.Join(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SpoonWitch");
    public static string GameDataPath{get; private set;} = string.Empty;
    public static readonly SwSettings Settings = new();
    public static readonly PsVm Vm = new();
    private static void Main()
    {
        if (ErEngine.IsDebug)
        {
            string filepath = Path.Join(UserDataPath, Path.Join("debug", "game_data_path.txt"));
            GameDataPath = File.ReadAllText(filepath).Trim();
        }
        else GameDataPath = "game_data";
        // load settings
        // the pre load is called here, before the engine is initialized
        // the rest of the settings are loaded in the client's init method.
        Settings.PreLoad();
        Vm.Reset();
        SwClient client = new();
        ErEngine.Run(client);
    }
}
