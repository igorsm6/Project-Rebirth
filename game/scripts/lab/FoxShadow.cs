using Godot;

namespace Rebirth.Game;

/// <summary>Sombra oval sob a raposa (desenhada atrás dela).</summary>
public partial class FoxShadow : Node2D
{
    public override void _Ready() { ShowBehindParent = true; ZIndex = -1; }
    public override void _Draw()
    {
        DrawSetTransform(new Vector2(0, -1), 0, new Vector2(1, 0.34f));
        DrawCircle(Vector2.Zero, 15, new Color(0.05f, 0.1f, 0.05f, 0.33f));
    }
}
