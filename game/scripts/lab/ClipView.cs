using System.Collections.Generic;
using Godot;
using Rebirth.Domain.Animation;

namespace Rebirth.Game;

/// <summary>
/// Desenha um quadro de uma animação do catálogo com os pés exatamente na origem do nó.
/// Serve tanto para a raposa no mundo (versão 64 px) quanto para o painel HD (versão 128 px).
/// </summary>
public partial class ClipView : Node2D
{
    public const string Root = "res://assets/characters/fox/";
    private static readonly Dictionary<string, Texture2D?> Cache = new();

    public bool UseHd { get; set; }
    public bool ShowCell { get; set; }
    public bool ShowFeet { get; set; }

    private readonly Sprite2D _sprite = new() { Centered = false, TextureFilter = TextureFilterEnum.Nearest };
    private AnimationFamily? _family;
    private AnimationClip? _clip;
    private int _frame;

    public override void _Ready() => AddChild(_sprite);

    public static Texture2D? Load(string rel)
    {
        if (string.IsNullOrEmpty(rel)) return null;
        string path = Root + rel;
        if (!Cache.TryGetValue(path, out var t))
        {
            t = ResourceLoader.Exists(path) ? GD.Load<Texture2D>(path) : null;
            Cache[path] = t;
        }
        return t;
    }

    public bool Show(AnimationFamily family, AnimationClip clip, int frame)
    {
        _family = family; _clip = clip; _frame = frame;
        var tex = Load(UseHd ? clip.HdFile : clip.GameFile);
        _sprite.Visible = tex != null;
        if (tex == null) { QueueRedraw(); return false; }
        int w = UseHd ? family.HdCellWidth : family.CellWidth, h = UseHd ? family.HdCellHeight : family.CellHeight;
        int px = UseHd ? family.HdPivotX : family.PivotX, py = UseHd ? family.HdPivotY : family.PivotY;
        _sprite.Texture = tex;
        _sprite.RegionEnabled = true;
        _sprite.RegionRect = new Rect2(frame * w, 0, w, h);
        _sprite.Position = new Vector2(-px, -py);
        QueueRedraw();
        return true;
    }

    public override void _Draw()
    {
        if (_family == null) return;
        int w = UseHd ? _family.HdCellWidth : _family.CellWidth, h = UseHd ? _family.HdCellHeight : _family.CellHeight;
        int px = UseHd ? _family.HdPivotX : _family.PivotX, py = UseHd ? _family.HdPivotY : _family.PivotY;
        float lw = UseHd ? 1 : 0.5f;
        if (ShowCell)
            DrawRect(new Rect2(-px, -py, w, h), new Color(UiTheme.Violeta, 0.9f), false, lw);
        if (ShowFeet)
        {
            DrawLine(new Vector2(-w * 0.6f, 0), new Vector2(w * 0.6f, 0), new Color(UiTheme.Ouro, 0.95f), lw);
            DrawLine(new Vector2(0, -4), new Vector2(0, 4), new Color(UiTheme.Faltando, 0.95f), lw);
            DrawCircle(Vector2.Zero, UseHd ? 2.5f : 1.2f, UiTheme.Faltando);
        }
    }
}
