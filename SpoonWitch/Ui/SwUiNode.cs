using ErisLogging;
using ErisMath;
using Prion.Node;

namespace SpoonWitch.Ui;

public abstract class SwUiNode
{
    public readonly List<SwUiNode> Children = [];
    public SwUiNode? Parent{get; private set;}
    public virtual ErVec2 MinSize => ErVec2.Zero;
    protected ErVec2 Size = ErVec2.Zero;
    public ErVec2 Position = ErVec2.Zero;
    private bool _IsVisible = false;
    public bool IsVisible
    {
        get => _IsVisible;
        set
        {
            if(value != _IsVisible) SetVisible(value);
        }
    }
    private bool _IsAwake = false;
    public bool IsAwake
    {
        get => _IsAwake;
        set
        {
            if(value != _IsAwake) SetAwake(value);
        }
    }
    private bool _HasFocus = false;
    public bool HasFocus
    {
        get => _HasFocus;
    }
    public virtual bool CanFocus => false;
    public SwUiNode(PriNode priNode)
    {
        if(priNode.TryGet("visible", out bool b)) SetVisible(b);
        else SetVisible(true);
        if(priNode.TryGet("children", out PriList list))
        {
            foreach (var childData in list.Values)
            {
                if(!TryFromPrion(childData, out var child)) continue;
                AddChild(child);
            }
        }
    }
    public void AddChild(SwUiNode child)
    {
        Children.Add(child);
        child.Parent = this;
    }
    public virtual void Draw()
    {
        foreach (var child in Children)
        {
            if(child.IsVisible) child.Draw();
        }
    }
    public virtual void HandleInput(SwUiEvent uiEvent){}
    protected void SetVisible(bool isVisible)
    {
        _IsVisible = isVisible;
    }
    protected void SetAwake(bool isAwake)
    {
        _IsAwake = isAwake;
        if(isAwake) Wake();
        else Sleep();
    }
    protected virtual void Wake(){}
    protected virtual void Sleep(){}
    public void SetFocus(bool hasFocus)
    {
        _HasFocus = hasFocus;
        if(hasFocus) GainFocus();
        else LoseFocus();
    }
    protected virtual void GainFocus(){}
    protected virtual void LoseFocus(){}
    public static bool TryFromPrion(PriNode priNode, out SwUiNode uiNode)
    {
        uiNode = null!;
        if(!priNode.TryGet("type", out string type))
        {
            ErLog.Error("ui node is missing type");
            return false;
        }
        try
        {
            switch (type)
            {
                case "menu_holder":
                    uiNode = new SwMenuHolder(priNode);
                    break;
                case "menu":
                    uiNode = new SwMenu(priNode);
                    break;
                case "label":
                    uiNode = new SwLabel(priNode);
                    break;
                case "button":
                    uiNode = new SwButton(priNode);
                    break;
                default:
                    ErLog.Warn($"unknown node type '{type}'");
                    return false;
            }
        }
        catch{}
        return uiNode is not null;
    }

}
