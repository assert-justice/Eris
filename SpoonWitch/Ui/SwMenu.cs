using ErisLogging;
using Prion.Node;

namespace SpoonWitch.Ui;

public class SwMenu : SwUiNode
{
    public readonly string Id;
    public SwMenu(PriNode priNode) : base(priNode)
    {
        if(!priNode.TryGet("id", out string id)) ErLog.Throw("menu missing id field");
        Id = id;
    }
}
