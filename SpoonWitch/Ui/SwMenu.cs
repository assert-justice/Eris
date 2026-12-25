using ErisLogging;
using Prion.Node;

namespace SpoonWitch.Ui;

public class SwMenu : SwUiNode
{
    public readonly string Id;
    private readonly List<SwUiNode> Focusable = [];
    private SwUiNode? FocusNode;
    public SwMenu(PriNode priNode) : base(priNode)
    {
        if(!priNode.TryGet("id", out string id)) ErLog.Throw("menu missing id field");
        Id = id;
    }
    protected override void Wake()
    {
        base.Wake();
        double y = 0;
        Focusable.Clear();
        foreach (var child in Children)
        {
            if(!child.IsVisible) continue;
            child.Position = new(0,y);
            y += child.MinSize.Y;
            if(child.CanFocus) Focusable.Add(child);
        }
        if(Focusable.Count > 0)
        {
            FocusNode = Focusable[0];
            FocusNode.SetFocus(true);
        }
    }
}
