using System.Text.Json.Nodes;
using Prion.Node;
using Prion.Parser;

namespace Prion;

public static class PriLoad
{
    public static bool TryLoadJson(string filepath, out PriNode node, out string error)
    {
        error = string.Empty;
        node = PriNull.Null;
        if (!File.Exists(filepath))
        {
            error = $"no file exists at path '{filepath}'";
            return false;
        }
        string src;
        JsonNode? jsonNode;
        try
        {
            src = File.ReadAllText(filepath);
        }
        catch
        {
            error = $"could not read from file at path '{filepath}'";
            return false;
        }
        try
        {
            jsonNode = JsonNode.Parse(src);
        }
        catch
        {
            error = $"could not parse json from file at path '{filepath}'";
            return false;
        }
        node = PriParser.Parser.JsonToPrion(jsonNode);
        return true;
    }
}
