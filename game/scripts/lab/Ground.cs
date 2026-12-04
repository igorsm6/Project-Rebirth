using System;
using Godot;

namespace Rebirth.Game;

/// <summary>
/// Pedaço de chão do Vale das Raízes gerado por código (grama com variações, trilha de terra e tufos),
/// na paleta do GDD. É um cenário de teste: a arte definitiva do Vale vem na etapa D03.
/// Também desenha a grade de 16/32 px (tiles de 32 do GDD) quando ligada.
/// </summary>
public partial class Ground : Node2D
{
    public const int Width = 640, Height = 400;
    public bool ShowGrid { get; set; }

    private static readonly Color G1 = new("42683D"), G2 = new("80A85D"), G3 = new("B8CB78"), Dirt = new("947253"), DirtLight = new("D8BC80"), Water = new("76B4BD");

    public override void _Ready()
    {
        var img = Image.CreateEmpty(Width, Height, false, Image.Format.Rgba8);
        var rng = new Random(20261204);
        // base de grama com manchas suaves
        for (int y = 0; y < Height; y++)
        for (int x = 0; x < Width; x++)
        {
            double n = Math.Sin(x * 0.045) * Math.Cos(y * 0.06) + Math.Sin((x + y) * 0.021) * 0.6;
            var c = n > 0.55 ? G2.Lerp(G3, 0.25f) : n > -0.2 ? G2 : G2.Lerp(G1, 0.35f);
            if (rng.NextDouble() < 0.06) c = c.Lerp(G1, 0.45f);
            if (rng.NextDouble() < 0.02) c = c.Lerp(G3, 0.6f);
            img.SetPixel(x, y, c);
        }
        // trilha de terra curva atravessando o campo
        for (int x = 0; x < Width; x++)
        {
            int cy = (int)(250 + Math.Sin(x * 0.012) * 40);
            for (int dy = -14; dy <= 14; dy++)
            {
                int y = cy + dy;
                if (y < 0 || y >= Height) continue;
                bool edge = Math.Abs(dy) > 11;
                var c = edge ? Dirt.Lerp(G1, 0.35f) : (rng.NextDouble() < 0.12 ? DirtLight.Lerp(Dirt, 0.4f) : Dirt.Lerp(DirtLight, 0.18f));
                img.SetPixel(x, y, c);
            }
        }
        // laguinho no canto
        for (int y = 30; y < 110; y++)
        for (int x = 470; x < 610; x++)
        {
            double dx = (x - 540) / 70.0, dy = (y - 70) / 40.0, d = dx * dx + dy * dy;
            if (d < 1) img.SetPixel(x, y, d > 0.85 ? G1.Lerp(Water, 0.3f) : Water.Lerp(new Color("4D9697"), (float)(d * 0.6)));
        }
        // tufos e florzinhas (estáticos)
        for (int i = 0; i < 260; i++)
        {
            int x = rng.Next(2, Width - 2), y = rng.Next(3, Height - 1);
            var under = img.GetPixel(x, y);
            if (under.B > 0.5f || under.R > 0.5f) continue; // fora da água e da trilha
            if (rng.NextDouble() < 0.8)
            {
                img.SetPixel(x, y, G1); img.SetPixel(x - 1, y - 1, G1); img.SetPixel(x + 1, y - 1, G1); img.SetPixel(x, y - 2, G1.Lerp(G2, 0.3f));
            }
            else
            {
                var fc = rng.NextDouble() < 0.5 ? new Color("D984AE") : new Color("F0E4CA");
                img.SetPixel(x, y, fc); img.SetPixel(x, y + 1, G1);
            }
        }
        AddChild(new Sprite2D { Texture = ImageTexture.CreateFromImage(img), Centered = false, ZIndex = -10, TextureFilter = TextureFilterEnum.Nearest });
    }

    public override void _Draw()
    {
        // borda do campo
        DrawRect(new Rect2(0, 0, Width, Height), new Color(0, 0, 0, 0.35f), false, 2);
        if (!ShowGrid) return;
        for (int x = 0; x <= Width; x += 16)
            DrawLine(new Vector2(x, 0), new Vector2(x, Height), new Color(1, 1, 1, x % 32 == 0 ? 0.22f : 0.09f), 0.5f);
        for (int y = 0; y <= Height; y += 16)
            DrawLine(new Vector2(0, y), new Vector2(Width, y), new Color(1, 1, 1, y % 32 == 0 ? 0.22f : 0.09f), 0.5f);
    }

    public void SetGrid(bool on) { ShowGrid = on; QueueRedraw(); }
}
