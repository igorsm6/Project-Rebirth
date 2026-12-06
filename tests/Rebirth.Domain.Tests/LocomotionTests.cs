using System.Collections.Generic;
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
    [InlineData(800)]   // Adendo 006: 0,75× da velocidade atual
    [InlineData(923)]   // Adendo 006: 0,65× da velocidade atual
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

    // ---------- Adendo 006: esquiva 600/800/923 ms ----------

    [Theory]
    [InlineData(600)]
    [InlineData(800)]
    [InlineData(923)]
    public void EsquivaAdendo006CancelamentoEm80PorCentoEntregaADistancia(double ms)
    {
        foreach (var d in Direction8Extensions.All())
        {
            var l = New();
            l.Tuning.DodgeDurationMs = ms;                       // cancelamento padrão em 80%
            var (vx, vy) = d.ToVector();
            l.Step(new LocomotionInput(vx, vy, false, true, false, false), 0.0);
            double t = 0; float dist = 0;
            while (l.State == LocomotionState.Dodge && t < 5) { var (dx, dy) = l.Step(Move(vx, vy), 1 / 60.0); dist += MathF.Sqrt(dx * dx + dy * dy); t += 1 / 60.0; }
            Assert.InRange(t * 1000, ms * 0.8 - 17, ms * 0.8 + 17);   // sai andando a partir de 80%
            Assert.Equal(l.Tuning.DodgeDistance, dist, 1);             // sem perder distância
            Assert.Equal(LocomotionState.Walk, l.State);
        }
    }

    [Theory]
    [InlineData(600)]
    [InlineData(800)]
    [InlineData(923)]
    public void EsquivaAdendo006AnimacaoAcompanhaADuracao(double ms)
    {
        var l = New();
        l.Tuning.DodgeDurationMs = ms;
        l.Step(new LocomotionInput(0, 0, false, true, false, false), 0.0);
        Assert.Equal(l.Clip.Clip.TotalMs / ms, l.PlaybackRate, 6);
        Assert.Equal(ms, l.ActionDurationMs, 6);
    }

    // ---------- Adendo 006: piloto ataque leve Sul V02 com avanço real ----------

    private static (float x, float y, double tMs, List<(double t, float y)> curve) Golpe(Locomotion l, Direction8 facing, double dt = 1 / 120.0)
    {
        var (fx, fy) = facing.ToVector();
        l.Step(Move(fx, fy), 0.001); l.Step(None, 0.001);          // vira para a direção e para
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.0);
        float x = 0, y = 0; double t = 0; var curve = new List<(double, float)>();
        while (l.State == LocomotionState.LightAttack && t < 3) { var (dx, dy) = l.Step(None, dt); x += dx; y += dy; t += dt; curve.Add((t * 1000, MathF.Sqrt(x * x + y * y))); }
        return (x, y, t * 1000, curve);
    }

    [Fact]
    public void AtaqueLeveSulBaselineContinuaV01Com6px()
    {
        var l = New();
        var (x, y, ms, _) = Golpe(l, Direction8.S);
        Assert.InRange(ms, 1280 - 20, 1280 + 20);
        Assert.Equal(0, x, 3);
        Assert.Equal(l.Tuning.AttackLunge, y, 2);
        Assert.Equal(6f, l.Tuning.AttackLunge);
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(4f)]
    [InlineData(8f)]
    public void PilotoSulV02AvancaDeVerdadeSoNosQuadros10a12(float px)
    {
        var l = New();
        l.Tuning.LightAttackPilot = "V02"; l.Tuning.PilotLunge = px;
        l.Step(None, 0.001);
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.0);
        Assert.Equal(ClipState.Pilot, l.Clip.Clip.State);
        Assert.EndsWith("ataque_leve_S_V02.png", l.Clip.Clip.GameFile);
        l = New(); l.Tuning.LightAttackPilot = "V02"; l.Tuning.PilotLunge = px;
        var (x, y, ms, curve) = Golpe(l, Direction8.S);
        Assert.InRange(ms, 1280 - 20, 1280 + 20);                     // timing do golpe inalterado
        Assert.Equal(0, x, 3);                          // só para o Sul
        Assert.Equal(px, y, 2);                         // avanço real total, sem voltar
        foreach (var (t, d) in curve)
        {
            if (t <= 720 - 9) Assert.Equal(0, d, 3);    // antes do Q10 (9 × 80 ms): parado
            if (t >= 960 + 9) Assert.Equal(px, d, 2);   // depois do Q12: já chegou e fica
        }
        for (int i = 1; i < curve.Count; i++) Assert.True(curve[i].y >= curve[i - 1].y - 1e-4, "nunca recua");
        float maxStep = 0;
        for (int i = 1; i < curve.Count; i++) maxStep = MathF.Max(maxStep, curve[i].y - curve[i - 1].y);
        // curva suave em 240 ms: pico = 1,5 × média → 1,5 × px × (1/120 s) / 0,24 s ≈ 0,052 × px por quadro
        Assert.True(maxStep <= px * 0.053f + 1e-3, $"passo máximo {maxStep} px a 120 FPS: sem teleporte");
    }

    [Fact]
    public void PilotoSoMudaOSulOutrasDirecoesEAtaquePesadoFicamNoBaseline()
    {
        foreach (var d in Direction8Extensions.All())
        {
            if (d == Direction8.S) continue;
            var l = New(); l.Tuning.LightAttackPilot = "V02"; l.Tuning.PilotLunge = 8;
            var (x, y, _, _) = Golpe(l, d);
            Assert.Equal(6f, MathF.Sqrt(x * x + y * y), 2);
        }
        var h = New(); h.Tuning.LightAttackPilot = "V02"; h.Tuning.PilotLunge = 8;
        h.Step(new LocomotionInput(0, 0, false, false, false, true), 0.0);
        Assert.Equal(LocomotionState.HeavyAttack, h.State);
        Assert.NotEqual(ClipState.Pilot, h.Clip.Clip.State);
    }

    [Fact]
    public void PilotoRepetidoAcumulaENaoVoltaAOrigem()
    {
        var l = New(); l.Tuning.LightAttackPilot = "V02"; l.Tuning.PilotLunge = 8;
        float y = 0;
        for (int k = 0; k < 3; k++) y += Golpe(l, Direction8.S).y;
        Assert.Equal(24f, y, 2);
        Assert.Equal(LocomotionState.Idle, l.State);
    }

    [Fact]
    public void PilotoComBufferEmendaOSegundoGolpe()
    {
        var l = New(); l.Tuning.LightAttackPilot = "V02"; l.Tuning.PilotLunge = 4;
        l.Step(new LocomotionInput(0, 0, false, false, true, false), 0.0);
        float y = 0; double t = 0; bool second = false;
        while (t < 3)
        {
            bool press = t > 1.10 && t < 1.12;              // aperta de novo perto do fim (buffer de 300 ms)
            var (_, dy) = l.Step(new LocomotionInput(0, 0, false, false, press, false), 1 / 60.0);
            y += dy; t += 1 / 60.0;
            if (t > 1.3 && l.State == LocomotionState.LightAttack) second = true;
            if (second && l.State == LocomotionState.Idle) break;
        }
        Assert.True(second);
        Assert.Equal(8f, y, 2);
    }
}
