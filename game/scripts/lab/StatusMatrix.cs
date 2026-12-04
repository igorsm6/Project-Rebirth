using System;
using System.Linq;
using Godot;
using Rebirth.Domain.Animation;

namespace Rebirth.Game;

/// <summary>Quadro 6 famílias × 8 direções colorido pelo estado. Clicar escolhe a animação no modo Inspecionar.</summary>
public partial class StatusMatrix : Control
{
    public AnimationCatalog? Catalog { get; set; }
    public Action<string, Direction8>? OnPick;
    public string SelFamily = "";
    public Direction8 SelDir = Direction8.S;

    private const int LabelW = 92, Cell = 30, Head = 18;
    private static readonly string[] Short = { "parado", "caminhada", "corrida", "esquiva", "at. leve", "at. pesado" };

    public override void _Ready()
    {
        CustomMinimumSize = new Vector2(LabelW + Cell * 8, Head + Cell * 6);
        MouseFilter = MouseFilterEnum.Stop;
    }

    public override void _Draw()
    {
        if (Catalog == null) return;
        var font = UiTheme.Regular;
        var dirs = Direction8Extensions.All().ToArray();
        for (int c = 0; c < 8; c++)
            DrawString(font, new Vector2(LabelW + c * Cell, 13), dirs[c].Code(), HorizontalAlignment.Center, Cell, 12, UiTheme.Ouro);
        int r = 0;
        foreach (var fam in Catalog.Families.Values)
        {
            DrawString(font, new Vector2(0, Head + r * Cell + 20), r < Short.Length ? Short[r] : fam.Id, HorizontalAlignment.Left, LabelW, 13, UiTheme.Marfim);
            for (int c = 0; c < 8; c++)
            {
                var clip = fam.Clips[dirs[c]];
                var rect = new Rect2(LabelW + c * Cell + 2, Head + r * Cell + 2, Cell - 4, Cell - 4);
                DrawRect(rect, new Color(UiTheme.StateColor(clip.State), clip.State == ClipState.Missing ? 0.35f : 0.85f));
                if (fam.Id == SelFamily && dirs[c] == SelDir) DrawRect(rect.Grow(2), UiTheme.Marfim, false, 2);
            }
            r++;
        }
    }

    public override void _GuiInput(InputEvent e)
    {
        if (Catalog == null || e is not InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left } mb) return;
        int c = (int)((mb.Position.X - LabelW) / Cell), r = (int)((mb.Position.Y - Head) / Cell);
        if (c < 0 || c > 7 || r < 0 || r >= Catalog.Families.Count) return;
        var fam = Catalog.Families.Values.ElementAt(r);
        OnPick?.Invoke(fam.Id, (Direction8)c);
        AcceptEvent();
    }

    public void Select(string fam, Direction8 d) { SelFamily = fam; SelDir = d; QueueRedraw(); }
}
