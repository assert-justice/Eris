using ErisLogging;
using Prion;
using Prion.Node;

namespace SpoonWitch.Input;

public class SwInputProfileManager
{
    private readonly Dictionary<string, PriNode> ProfileLookup = [];
    public bool TryLoad()
    {
        string inputPath = Path.Join(SwApp.GameDataPath, "default_input_settings.json");
        if(!PriLoad.TryLoadJson(inputPath, out var defaultInputs, out var error))
        {
            ErLog.Error($"failed to load default inputs with error: {error}");
            return false;
        }
        ProfileLookup.Add("default", defaultInputs);
        return true;
    }
    public bool TryGetProfile(string name, out PriNode profile)
    {
        return ProfileLookup.TryGetValue(name, out profile!);
    }
}
