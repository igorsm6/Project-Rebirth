using System;
using System.IO;
using Rebirth.Domain.Animation;
using Rebirth.Domain.Characters;
using Xunit;

namespace Rebirth.Domain.Tests;

public class LocomotionTests
{
    private static Locomotion New() => new(AnimationCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fox.json"))));
    private static LocomotionInput Move(float x, float y, bool run = false) => new(x, y, run, false, false, false);
    private static readonly LocomotionInput None = new(0, 0, false, false, false, false);

    [Fact]
    public void ComecaParadoOlhandoParaOSul()
    {
        var l = New();
        Assert.Equal(LocomotionState.Idle, l.State);
        Assert.Equal(Direction8.S, l.Facing);
    }

    [Fact]
    public void AndarECorrerViramEMovem()
    {
        var l = New();
        var (dx, _) = l.Step(Move(1, 0), 0.1);
        Assert.Equal(LocomotionState.Walk, l.State);
        Assert.Equal(Direction8.L, l.Facing);
        Assert.Equal(l.Tuning.WalkSpeed * 0.1f, dx, 3);
        var (rx, _) = l.Step(Move(1, 0, run: true), 0.1);
        Assert.Equal(LocomotionState.Run, l.State);
        Assert.Equal(l.Tuning.RunSpeed * 0.1f, rx, 3);
        l.Step(None, 0.1);
        Assert.Equal(LocomotionState.Idle, l.State);
        Assert.Equal(Direction8.L, l.Facing); // continua olhando para onde estava
    }

    [Fact]
    public void DiagonalNaoEhMaisRapida()
    {
        var l = New();
        var (dx, dy) = l.Step(Move(1, 1), 1.0);
        Assert.Equal(l.Tuning.WalkSpeed, MathF.Sqrt(dx * dx + dy * dy), 2);
    }

    [Fact]
    public void AtaqueDuraOTempoDaAnimacaoETravaADirecao()
    {
        var l = New();
        l.Step(Move(0, -1), 0.05);          // vira para o Norte
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.016);
        Assert.Equal(LocomotionState.LightAttack, l.State);
        int total = l.Clip.Clip.TotalMs;
        double t = 0;
        while (t < total / 1000.0 - 0.05)
        {
            l.Step(Move(1, 0), 0.02);        // tenta virar durante o golpe
            t += 0.02;
            Assert.Equal(LocomotionState.LightAttack, l.State);
            Assert.Equal(Direction8.N, l.Facing);
        }
        for (int i = 0; i < 10; i++) l.Step(Move(1, 0), 0.02);
        Assert.Equal(LocomotionState.Walk, l.State);  // terminou e voltou a andar
    }

    [Fact]
    public void EsquivaPercorreADistanciaConfigurada()
    {
        var l = New();
        l.Step(new LocomotionInput(1, 0, false, true, false, false), 0.016);
        Assert.Equal(LocomotionState.Dodge, l.State);
        float sum = 0;
        for (int i = 0; i < 400 && l.State == LocomotionState.Dodge; i++) sum += l.Step(Move(1, 0), 0.01).dx;
        Assert.Equal(l.Tuning.DodgeDistance, sum, 1);
    }

    [Fact]
    public void DirecaoFaltandoUsaVizinhaSemQuebrar()
    {
        var l = New();
        l.Step(Move(1, 1), 0.05);   // vira para o Sudeste
        l.Step(new LocomotionInput(0, 0, false, false, false, true), 0.0); // ataque pesado Sudeste ainda não existe
        Assert.Equal(LocomotionState.HeavyAttack, l.State);
        Assert.Equal(Direction8.SE, l.Facing);
        Assert.True(l.Clip.IsFallback);
    }

    [Fact]
    public void CaminhadaNordesteParaNoParadoNordeste()
    {
        var l = New();
        l.Step(Move(1, -1), 0.05);
        Assert.Equal(LocomotionState.Walk, l.State);
        Assert.False(l.Clip.IsFallback);
        l.Step(None, 0.05);
        Assert.Equal(LocomotionState.Idle, l.State);
        Assert.Equal(Direction8.NE, l.Facing);
        Assert.False(l.Clip.IsFallback);             // agora usa o Idle Nordeste de verdade
        Assert.Equal(Direction8.NE, l.Clip.Clip.Direction);
    }

    [Fact]
    public void EsquivaDuraOTempoConfiguradoEPassaPorTodosOsQuadros()
    {
        var l = New();
        l.Tuning.DodgeCancelAt = 1.0;                         // sem cancelamento: mede a esquiva inteira
        // Todas as esquivas têm 600 ms; com a duração em 300 ms a animação toca a 2×, sem pular quadros.
        l.Tuning.DodgeDurationMs = 300;
        l.Step(new LocomotionInput(-0.7f, 0.7f, false, true, false, false), 0.0);
        Assert.Equal(LocomotionState.Dodge, l.State);
        Assert.Equal(2.0, l.PlaybackRate, 3);
        var seen = new System.Collections.Generic.HashSet<int>();
        double t = 0;
        while (l.State == LocomotionState.Dodge && t < 5)
        {
            seen.Add(l.CurrentFrame);
            l.Step(Move(-0.7f, 0.7f), 0.004); t += 0.004;
        }
        Assert.InRange(t * 1000, l.Tuning.DodgeDurationMs - 20, l.Tuning.DodgeDurationMs + 20);
        Assert.True(seen.Count >= 15, $"quadros vistos: {seen.Count}");
    }

    [Theory]
    [InlineData(500)]
    [InlineData(600)]
    [InlineData(700)]
    public void EsquivaNasDuracoesDeTesteMantemDistancia(double ms)
    {
        var l = New();
        l.Tuning.DodgeDurationMs = ms; l.Tuning.DodgeCancelAt = 1.0;
        l.Step(new LocomotionInput(0, 0, false, true, false, false), 0.0);
        double t = 0; float d = 0;
        while (l.State == LocomotionState.Dodge && t < 5) { var (dx, dy) = l.Step(None, 1 / 60.0); d += MathF.Sqrt(dx * dx + dy * dy); t += 1 / 60.0; }
        Assert.InRange(t * 1000, ms - 17, ms + 17);
        Assert.Equal(l.Tuning.DodgeDistance, d, 1);
    }

    [Fact]
    public void EsquivaSudesteV03MostraOs16QuadrosNoTempoReal()
    {
        var l = New();
        l.Tuning.DodgeCancelAt = 1.0;
        l.Step(new LocomotionInput(0.7f, 0.7f, false, true, false, false), 0.0);
        Assert.Equal(Direction8.SE, l.Clip.Clip.Direction);
        Assert.Equal(1.0, l.PlaybackRate, 3);                  // clipe já tem 600 ms: sem aceleração
        var seen = new System.Collections.Generic.HashSet<int>();
        double t = 0;
        while (l.State == LocomotionState.Dodge && t < 5) { seen.Add(l.CurrentFrame); l.Step(None, 0.005); t += 0.005; }
        Assert.Equal(16, seen.Count);
    }

    [Fact]
    public void AtaqueLeveSulV01MantemOTempoDoGolpe()
    {
        var l = New();
        l.Step(Move(0, 1), 0.05);
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.0);
        Assert.Equal(LocomotionState.LightAttack, l.State);
        Assert.Equal(Direction8.S, l.Clip.Clip.Direction);
        Assert.Equal(1280, l.Clip.Clip.TotalMs);              // mesmo tempo da variante anterior e das outras direções
        double t = 0;
        while (l.State == LocomotionState.LightAttack && t < 5) { l.Step(None, 0.01); t += 0.01; }
        Assert.Equal(LocomotionState.Idle, l.State);          // recupera para o Idle Sul
        Assert.Equal(Direction8.S, l.Facing);
        Assert.InRange(t * 1000, 1270, 1300);
    }

    [Fact]
    public void FimDaEsquivaPodeSerCanceladoAndando()
    {
        var l = New();
        l.Step(new LocomotionInput(1, 0, false, true, false, false), 0.0);
        double t = 0;
        while (l.State == LocomotionState.Dodge && t < 5) { l.Step(Move(1, 0), 0.01); t += 0.01; }
        Assert.Equal(LocomotionState.Walk, l.State);
        Assert.InRange(t * 1000, l.Tuning.DodgeDurationMs * l.Tuning.DodgeCancelAt - 15, l.Tuning.DodgeDurationMs * l.Tuning.DodgeCancelAt + 15);
    }

    [Fact]
    public void EsquivaSemDirecionalNaoCancelaAntes()
    {
        var l = New();
        l.Step(new LocomotionInput(0, 0, false, true, false, false), 0.0);
        double t = 0;
        while (l.State == LocomotionState.Dodge && t < 5) { l.Step(None, 0.01); t += 0.01; }
        Assert.Equal(LocomotionState.Idle, l.State);
        Assert.InRange(t * 1000, l.Tuning.DodgeDurationMs - 15, l.Tuning.DodgeDurationMs + 15);
    }

    [Fact]
    public void QuadroAvancaComOTempo()
    {
        var l = New();
        l.Step(Move(1, 0), 0.0);
        int f0 = l.CurrentFrame;
        l.Step(Move(1, 0), 0.25);
        Assert.NotEqual(f0, l.CurrentFrame);
    }

    [Fact]
    public void ComandoApertadoNoFimDaAcaoSaiLogoDepois()
    {
        var l = New();
        l.Step(new LocomotionInput(0, 1, false, true, false, false), 0.016); // esquiva
        int total = l.Clip.Clip.TotalMs;
        double t = 0.016;
        while (t < total / 1000.0 - 0.15) { l.Step(None, 0.02); t += 0.02; }
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.02);  // aperta ataque leve perto do fim
        for (int i = 0; i < 30 && l.State == LocomotionState.Dodge; i++) l.Step(None, 0.02);
        Assert.Equal(LocomotionState.LightAttack, l.State);
    }

    [Fact]
    public void ComandoMuitoCedoExpira()
    {
        var l = New();
        l.Step(new LocomotionInput(0, 1, false, true, false, false), 0.016);
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.02); // aperta logo no começo
        for (int i = 0; i < 300 && l.State == LocomotionState.Dodge; i++) l.Step(None, 0.02);
        Assert.Equal(LocomotionState.Idle, l.State);                         // esquiva longa: o comando expirou
    }
}
