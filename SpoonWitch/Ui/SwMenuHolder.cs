using ErisLogging;
using Prion.Node;
using PrionScript;

namespace SpoonWitch.Ui;

public class SwMenuHolder : SwUiNode
{
    private readonly Stack<string> MenuStack = [];
    private readonly Dictionary<string, SwMenu> MenuLookup = [];
    private SwMenu? CurrentMenu;
    public SwMenuHolder(PriNode priNode) : base(priNode)
    {
        SetAwake(true);
        if(!SwApp.Vm.TryAddFn("menu_set", SetMenuFn))
        {
            ErLog.Throw("failed to register menu_set callback");
        }
        if(!SwApp.Vm.TryAddFn("menu_back", PopMenuFn))
        {
            ErLog.Throw("failed to register menu_back callback");
        }
        foreach (var child in Children)
        {
            if(child is SwMenu menu)
            {
                if(MenuStack.Count == 0) MenuStack.Push(menu.Id);
                if(!MenuLookup.TryAdd(menu.Id, menu))
                {
                    ErLog.Throw($"duplicate menu id '{menu.Id}'");
                }
            }
        }
    }
    public override void Draw()
    {
        // base.Draw();
        HandleQueued();
        CurrentMenu?.Draw();
    }
    public override void HandleInput(SwUiEvent uiEvent)
    {
        base.HandleInput(uiEvent);
        switch (uiEvent)
        {
            case SwUiEvent.Cancel:
                PopMenu();
                // todo: handle pausing
                break;
            default:
                CurrentMenu?.HandleInput(uiEvent);
                break;
        }
    }
    public void SetMenu(string menuId)
    {
        if (!MenuLookup.ContainsKey(menuId))
        {
            ErLog.Warn($"invalid menu name {menuId}");
            return;
        }
        if(CurrentMenu is not null && CurrentMenu.Id == menuId) return;
        if (MenuStack.Contains(menuId))
        {
            while(MenuStack.TryPop(out var id) && id != menuId){}
        }
        MenuStack.Push(menuId);
    }
    private void SetMenuFn(PsVm vm)
    {
        if(!vm.TryPop(out string menuId))
        {
            ErLog.Error("set menu command missing id argument");
            return;
        }
        SetMenu(menuId);
    }
    public void PopMenu()
    {
        if(MenuStack.Count <= 1) return;
        MenuStack.Pop();
    }
    private void PopMenuFn(PsVm _)
    {
        PopMenu();
    }
    private void HandleQueued()
    {
        if(!MenuStack.TryPeek(out string? menuId)) return;
        if(CurrentMenu is null || CurrentMenu.Id != menuId)
        {
            if(!MenuLookup.TryGetValue(menuId, out var nextMenu))
            {
                ErLog.Warn($"invalid menu name {menuId}");
                return;
            }
            CurrentMenu?.IsAwake = false;
            CurrentMenu = nextMenu;
            nextMenu.IsAwake = true;
        }
    }
}
