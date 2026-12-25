using ErisCore.Renderer;
using ErisMath;
using Prion.Node;

namespace SpoonWitch.Ui;

public class SwButton : SwUiNode
{
    public override bool CanFocus => true;
    public override ErVec2 MinSize => TextNode.Size;
    private readonly ErText TextNode;
    private string BaseText = string.Empty;
    private string FocusText = string.Empty;
    public string Text
    {
        get => BaseText;
        set
        {
            BaseText = value;
            FocusText = "> " + value;
        }
    }
    public ErColor BaseColor = ErColor.White;
    public ErColor FocusColor = ErColor.Red;
    public SwButton(PriNode priNode) : base(priNode)
    {
        if(!priNode.TryGet("font_size", out float fontSize)) fontSize = 16;
        if(!priNode.TryGet("text", out string text)) text = string.Empty;
        Text = text;
        if(priNode.TryGet("font_color", out string fontColor) && ErColor.TryParse(fontColor, out var co)) BaseColor = co;
        if(priNode.TryGet("font_color_focus", out fontColor) && ErColor.TryParse(fontColor, out co)) FocusColor = co;
        TextNode = new(0, fontSize, text, BaseColor);
    }
    public override void Draw()
    {
        TextNode.Draw(Position);
        base.Draw();
    }
    protected override void GainFocus()
    {
        base.GainFocus();
        TextNode.Color = FocusColor;
        TextNode.Text = FocusText;
    }
    protected override void LoseFocus()
    {
        base.LoseFocus();
        TextNode.Color = BaseColor;
        TextNode.Text = BaseText;
    }
}
