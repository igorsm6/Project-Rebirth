using System;
using Godot;

namespace Rebirth.Game;

/// <summary>Paleta da marca (GDD seção 4) e atalhos para montar a interface por código.</summary>
public static class UiTheme
{
    public static readonly Color VerdeAncestral = new("14251F");
    public static readonly Color Ouro = new("D8BC80");
    public static readonly Color Marfim = new("F0E4CA");
    public static readonly Color VerdeRenascimento = new("78966A");
    public static readonly Color Violeta = new("8872B0");
    public static readonly Color AzulSilencio = new("20283D");
    public static readonly Color Cobre = new("B77C50");

    public static readonly Color Aprovado = new("8CDC96");
    public static readonly Color Variante = new("82BEFF");
    public static readonly Color Espelho = new("FFD26E");
    public static readonly Color Faltando = new("FF786E");
    public static readonly Color Piloto = new("D7A0FF");

    private static Theme? _theme;
    private static FontFile? _regular, _semi;
    public static FontFile Regular => _regular ??= GD.Load<FontFile>("res://assets/fonts/Inter-Regular.otf");
    public static FontFile SemiBold => _semi ??= GD.Load<FontFile>("res://assets/fonts/Inter-SemiBold.otf");

    public static StyleBoxFlat Box(Color bg, Color border, int borderW = 1, int radius = 6, int pad = 8)
    {
        var s = new StyleBoxFlat { BgColor = bg, BorderColor = border };
        s.SetBorderWidthAll(borderW);
        s.SetCornerRadiusAll(radius);
        s.SetContentMarginAll(pad);
        return s;
    }

    public static Theme Theme
    {
        get
        {
            if (_theme != null) return _theme;
            var t = new Theme { DefaultFont = Regular, DefaultFontSize = 15 };
            var btn = new Color("22352D");
            t.SetStylebox("normal", "Button", Box(btn, new Color("3A5245")));
            t.SetStylebox("hover", "Button", Box(new Color("2C4539"), Ouro));
            t.SetStylebox("pressed", "Button", Box(new Color("3E5A3A"), Ouro));
            t.SetStylebox("disabled", "Button", Box(new Color("1A2622"), new Color("26332D")));
            t.SetStylebox("focus", "Button", new StyleBoxEmpty());
            t.SetColor("font_color", "Button", Marfim);
            t.SetColor("font_hover_color", "Button", Ouro);
            t.SetColor("font_pressed_color", "Button", Ouro);
            t.SetColor("font_disabled_color", "Button", new Color("5C6A62"));
            t.SetColor("font_color", "Label", Marfim);
            t.SetColor("font_color", "CheckBox", Marfim);
            t.SetColor("font_hover_color", "CheckBox", Ouro);
            t.SetStylebox("normal", "OptionButton", Box(btn, new Color("3A5245")));
            t.SetStylebox("hover", "OptionButton", Box(new Color("2C4539"), Ouro));
            t.SetStylebox("pressed", "OptionButton", Box(new Color("3E5A3A"), Ouro));
            t.SetStylebox("focus", "OptionButton", new StyleBoxEmpty());
            t.SetColor("font_color", "OptionButton", Marfim);
            t.SetStylebox("panel", "PanelContainer", Box(new Color(0.06f, 0.11f, 0.09f, 0.94f), new Color("3A5245"), 1, 8, 12));
            t.SetConstant("separation", "VBoxContainer", 6);
            t.SetConstant("separation", "HBoxContainer", 6);
            t.SetConstant("h_separation", "GridContainer", 4);
            t.SetConstant("v_separation", "GridContainer", 4);
            _theme = t;
            return t;
        }
    }

    public static Label Label(string text, int size = 15, Color? color = null, bool bold = false)
    {
        var l = new Label { Text = text, Theme = Theme, AutowrapMode = TextServer.AutowrapMode.WordSmart, MouseFilter = Control.MouseFilterEnum.Ignore };
        l.AddThemeFontSizeOverride("font_size", size);
        if (bold) l.AddThemeFontOverride("font", SemiBold);
        if (color.HasValue) l.AddThemeColorOverride("font_color", color.Value);
        return l;
    }

    public static Button Btn(string text, Action onPress, int minW = 0)
    {
        var b = new Button { Text = text, FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(minW, 30) };
        b.Pressed += onPress;
        return b;
    }

    public static Color StateColor(Rebirth.Domain.Animation.ClipState s) => s switch
    {
        Rebirth.Domain.Animation.ClipState.Approved => Aprovado,
        Rebirth.Domain.Animation.ClipState.Variant => Variante,
        Rebirth.Domain.Animation.ClipState.MirroredTemporary => Espelho,
        Rebirth.Domain.Animation.ClipState.Pilot => Piloto,
        _ => Faltando,
    };

    public static string StateName(Rebirth.Domain.Animation.ClipState s) => s switch
    {
        Rebirth.Domain.Animation.ClipState.Approved => "aprovado",
        Rebirth.Domain.Animation.ClipState.Variant => "variante do backup",
        Rebirth.Domain.Animation.ClipState.MirroredTemporary => "espelho provisório",
        Rebirth.Domain.Animation.ClipState.Pilot => "piloto experimental (Adendo 006)",
        _ => "faltando",
    };
}
