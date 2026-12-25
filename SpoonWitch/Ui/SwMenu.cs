using ErisLogging;
using ErisMath;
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
    public override void HandleInput(SwUiEvent uiEvent)
    {
        base.HandleInput(uiEvent);
        switch (uiEvent)
        {
            case SwUiEvent.Down:
                FocusNext(1);
                break;
            case SwUiEvent.Up:
                FocusNext(-1);
                break;
            default:
                FocusNode?.HandleInput(uiEvent);
                break;
        }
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
            SetFocus(Focusable[0]);
        }
    }
    private void SetFocus(SwUiNode node)
    {
        FocusNode?.SetFocus(false);
        node.SetFocus(true);
        FocusNode = node;
    }
    private void FocusNext(int direction = 1)
    {
        if(FocusNode is null) return;
        int startIdx = Focusable.IndexOf(FocusNode!);
        int idx = startIdx;
        if(idx == -1)
        {
            ErLog.Warn("bad menu focus");
            return;
        }
        idx = ErMath.Mod(idx + direction, Focusable.Count);
        SetFocus(Focusable[idx]);
    }
}
