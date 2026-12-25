using ErisCore.Renderer;
using ErisMath;
using Prion.Node;

namespace SpoonWitch.Ui;

public class SwLabel : SwUiNode
{
    private readonly ErText TextNode;
    public override ErVec2 MinSize => TextNode.Size;
    public SwLabel(PriNode priNode) : base(priNode)
    {
        if(!priNode.TryGet("font_size", out float fontSize)) fontSize = 16;
        if(!priNode.TryGet("text", out string text)) text = string.Empty;
        ErColor color = ErColor.Green;
        if(priNode.TryGet("font_color", out string fontColor) && ErColor.TryParse(fontColor, out var co)) color = co;
        TextNode = new(0, fontSize, text, color);
    }
    public override void Draw()
    {
        base.Draw();
        TextNode.Draw(Position);
    }
}
