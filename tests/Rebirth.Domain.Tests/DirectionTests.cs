using Rebirth.Domain.Animation;
using Xunit;

namespace Rebirth.Domain.Tests;

public class DirectionTests
{
    [Theory]
    [InlineData(0f, 1f, Direction8.S)]
    [InlineData(1f, 1f, Direction8.SE)]
    [InlineData(1f, 0f, Direction8.L)]
    [InlineData(1f, -1f, Direction8.NE)]
    [InlineData(0f, -1f, Direction8.N)]
    [InlineData(-1f, -1f, Direction8.NO)]
    [InlineData(-1f, 0f, Direction8.O)]
    [InlineData(-1f, 1f, Direction8.SO)]
    [InlineData(0.9f, 0.3f, Direction8.L)]   // perto do Leste
    [InlineData(0.6f, 0.5f, Direction8.SE)]  // perto do Sudeste
    public void VetorViraDirecaoMaisProxima(float x, float y, Direction8 esperado)
        => Assert.Equal(esperado, DirectionResolver.FromVector(x, y, Direction8.N));

    [Fact]
    public void ZonaMortaMantemDirecaoAnterior()
        => Assert.Equal(Direction8.NO, DirectionResolver.FromVector(0.05f, 0.05f, Direction8.NO));

    [Fact]
    public void VetorDeIdaEVoltaBate()
    {
        foreach (var d in Direction8Extensions.All())
        {
            var (x, y) = d.ToVector();
            Assert.Equal(d, DirectionResolver.FromVector(x, y, Direction8.S));
        }
    }

    [Theory]
    [InlineData(Direction8.S, Direction8.N, 4)]
    [InlineData(Direction8.S, Direction8.SO, 1)]
    [InlineData(Direction8.NE, Direction8.SE, 2)]
    public void PassosEntreDirecoes(Direction8 a, Direction8 b, int passos) => Assert.Equal(passos, a.StepsTo(b));
}
