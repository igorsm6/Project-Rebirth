using System;
using System.Collections.Generic;

namespace Rebirth.Domain.Animation;

/// <summary>As oito direções do personagem, na ordem dos ponteiros do relógio a partir do Sul.</summary>
public enum Direction8
{
    S = 0,   // Sul ↓
    SE = 1,  // Sudeste ↘
    L = 2,   // Leste →
    NE = 3,  // Nordeste ↗
    N = 4,   // Norte ↑
    NO = 5,  // Noroeste ↖
    O = 6,   // Oeste ←
    SO = 7,  // Sudoeste ↙
}

public static class Direction8Extensions
{
    private static readonly string[] Names = { "Sul", "Sudeste", "Leste", "Nordeste", "Norte", "Noroeste", "Oeste", "Sudoeste" };

    public static string DisplayName(this Direction8 d) => Names[(int)d];

    /// <summary>Código usado nos arquivos ("S", "SE", "L"...).</summary>
    public static string Code(this Direction8 d) => d.ToString();

    public static bool TryParse(string code, out Direction8 d) => Enum.TryParse(code, ignoreCase: true, out d) && Enum.IsDefined(d);

    /// <summary>Distância em "passos" de 45° entre duas direções (0 a 4).</summary>
    public static int StepsTo(this Direction8 a, Direction8 b)
    {
        int diff = Math.Abs((int)a - (int)b) % 8;
        return Math.Min(diff, 8 - diff);
    }

    /// <summary>Vetor unitário na tela (y cresce para baixo).</summary>
    public static (float x, float y) ToVector(this Direction8 d)
    {
        // Sul = 90° na tela; cada passo gira 45° no sentido anti-horário visual (S → SE → L ...).
        double angle = Math.PI / 2 - (int)d * Math.PI / 4;
        return ((float)Math.Cos(angle), (float)Math.Sin(angle));
    }

    public static IEnumerable<Direction8> All()
    {
        for (int i = 0; i < 8; i++) yield return (Direction8)i;
    }
}

/// <summary>Converte um vetor de movimento (y para baixo) na direção de 8 setores mais próxima.</summary>
public static class DirectionResolver
{
    /// <param name="deadZone">Abaixo deste tamanho o vetor é ignorado e a direção anterior é mantida.</param>
    public static Direction8 FromVector(float x, float y, Direction8 previous, float deadZone = 0.2f)
    {
        if (x * x + y * y < deadZone * deadZone) return previous;
        // ângulo medido a partir do Sul, crescendo no sentido S → SE → L (horário invertido na tela)
        double angle = Math.Atan2(x, y); // Sul = 0, Leste = +90°
        int sector = (int)Math.Round(angle / (Math.PI / 4));
        sector = ((sector % 8) + 8) % 8;
        return (Direction8)sector;
    }
}
