using Godot;

namespace Rebirth.Game;

/// <summary>
/// Parede de teste do Lab (Adendo 006): obstáculo simples para conferir que o avanço do ataque e a
/// esquiva param no obstáculo em vez de atravessar. O Lab não tem física; a colisão é resolvida
/// no ponto dos pés, eixo por eixo, contra este retângulo.
/// </summary>
public partial class TestWall : Node2D
{
    public Rect2 Box { get; set; } = new(-30, 0, 60, 8);

    public override void _Draw()
    {
        DrawRect(Box, new Color("6E5A46"));
        DrawRect(new Rect2(Box.Position, new Vector2(Box.Size.X, 2)), new Color("A08C6E"));
        DrawRect(Box, new Color(0, 0, 0, 0.6f), filled: false, width: 1);
    }

    /// <summary>Move de <paramref name="from"/> para <paramref name="to"/> sem entrar na parede (eixo X, depois Y).</summary>
    public Vector2 Resolve(Vector2 from, Vector2 to)
    {
        var r = new Rect2(Position + Box.Position, Box.Size);
        var p = new Vector2(to.X, from.Y);
        if (r.HasPoint(p)) p.X = from.X;
        var q = new Vector2(p.X, to.Y);
        if (r.HasPoint(q)) q.Y = to.Y > from.Y ? r.Position.Y - 0.01f : r.End.Y + 0.01f;
        return q;
    }
}
