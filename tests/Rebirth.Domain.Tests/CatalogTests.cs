using System;
using System.IO;
using System.Linq;
using Rebirth.Domain.Animation;
using Xunit;

namespace Rebirth.Domain.Tests;

public class CatalogTests
{
    private static AnimationCatalog Real() => AnimationCatalog.FromJson(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "fox.json")));

    [Fact]
    public void CatalogoRealTemSeisFamilias()
    {
        var c = Real();
        Assert.Equal(new[] { "parado", "caminhada", "corrida", "esquiva", "ataque_leve", "ataque_pesado" }, c.Families.Keys);
        Assert.Equal(48, c.TotalSlots);
        Assert.Equal(46, c.TotalAvailable);
        Assert.Equal(64, c.BodyGamePx);
    }

    [Fact]
    public void QuadrosEDuracoesConsistentes()
    {
        foreach (var f in Real().Families.Values)
        foreach (var clip in f.Clips.Values.Where(c => c.State != ClipState.Missing))
        {
            Assert.Equal(clip.FrameCount, clip.FrameDurationsMs.Count);
            Assert.True(clip.TotalMs > 0);
            Assert.StartsWith("jogo_64/", clip.GameFile);
            Assert.StartsWith("hd_128/", clip.HdFile);
        }
    }

    [Fact]
    public void PeDentroDoQuadro()
    {
        foreach (var f in Real().Families.Values)
        {
            Assert.InRange(f.PivotX, 1, f.CellWidth - 1);
            Assert.InRange(f.PivotY, 1, f.CellHeight);
            Assert.Equal(f.CellWidth * 2, f.HdCellWidth);
        }
    }

    [Fact]
    public void DirecaoFaltandoCaiNaVizinhaEAvisa()
    {
        var c = Real();
        var r = c.Resolve("ataque_pesado", Direction8.SE);    // ataque pesado Sudeste ainda não existe
        Assert.True(r.IsFallback);
        Assert.Equal(Direction8.SE, r.Requested);
        Assert.Equal(1, r.Clip.Direction.StepsTo(Direction8.SE)); // usa Sul ou Leste
        var ok = c.Resolve("parado", Direction8.S);
        Assert.False(ok.IsFallback);
        Assert.Equal(ClipState.Approved, ok.Clip.State);
    }

    [Fact]
    public void ParadoNordesteIntegradoSemFallback()
    {
        var c = Real();
        var r = c.Resolve("parado", Direction8.NE);           // DIR-002 Idle Nordeste V01
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal(8, r.Clip.FrameCount);
        Assert.All(r.Clip.FrameDurationsMs, d => Assert.Equal(150, d));
        Assert.Equal(1200, r.Clip.TotalMs);
        Assert.Equal("jogo_64/parado/parado_NE.png", r.Clip.GameFile);
        Assert.Equal("hd_128/parado/parado_NE.png", r.Clip.HdFile);
    }

    [Fact]
    public void CorridaSudesteIntegradaSubstituiOEspelho()
    {
        var c = Real();
        var r = c.Resolve("corrida", Direction8.SE);          // DIR-004 Corrida Sudeste V01
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);      // antes: espelho provisório do SO
        Assert.Equal(12, r.Clip.FrameCount);
        Assert.All(r.Clip.FrameDurationsMs, d => Assert.Equal(60, d));
        Assert.Equal(720, r.Clip.TotalMs);
    }

    [Fact]
    public void CaminhadaNoroesteV02Integrada()
    {
        var c = Real();
        var r = c.Resolve("caminhada", Direction8.NO);        // DIR-003 Caminhada Noroeste V02
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);      // antes: espelho provisório do NE
        Assert.Equal(8, r.Clip.FrameCount);
        Assert.Equal(960, r.Clip.TotalMs);
        Assert.Equal("DIR-003/DIR-003_Caminhada_Sul_V01.gif", c.Families["caminhada"].Clips[Direction8.S].Source); // Sul V01 (Adendo 004)
    }

    [Fact]
    public void CaminhadaLesteV01Integrada()
    {
        var c = Real();
        var r = c.Resolve("caminhada", Direction8.L);         // DIR-003 Caminhada Leste V01 (QA-LAB-002)
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-003/DIR-003_Caminhada_Leste_V01.gif", r.Clip.Source);
        Assert.Equal(8, r.Clip.FrameCount);
        Assert.All(r.Clip.FrameDurationsMs, d => Assert.Equal(110, d));
        Assert.Equal(880, r.Clip.TotalMs);
    }

    [Fact]
    public void EsquivaSudesteV03Integrada()
    {
        var c = Real();
        var r = c.Resolve("esquiva", Direction8.SE);          // DIR-005 Esquiva Sudeste V03
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-005/DIR-005_Esquiva_Sudeste_V03.gif", r.Clip.Source);
        Assert.Equal(16, r.Clip.FrameCount);
        Assert.Equal(600, r.Clip.TotalMs);
    }

    [Fact]
    public void EsquivaLesteV02Integrada()
    {
        var c = Real();
        var r = c.Resolve("esquiva", Direction8.L);           // DIR-005 Esquiva Leste V02
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);      // antes: espelho provisório do Oeste
        Assert.Equal("DIR-005/DIR-005_Esquiva_Leste_V02.gif", r.Clip.Source);
        Assert.Equal(16, r.Clip.FrameCount);
        Assert.Equal(600, r.Clip.TotalMs);
    }

    [Fact]
    public void EsquivaNordesteV03Integrada()
    {
        var c = Real();
        var r = c.Resolve("esquiva", Direction8.NE);          // DIR-005 Esquiva Nordeste V03
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-005/DIR-005_Esquiva_Nordeste_V03.gif", r.Clip.Source);
        Assert.Equal(16, r.Clip.FrameCount);
        Assert.Equal(600, r.Clip.TotalMs);
    }

    [Fact]
    public void EsquivaNorteV02Integrada()
    {
        var c = Real();
        var r = c.Resolve("esquiva", Direction8.N);           // DIR-005 Esquiva Norte V02
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-005/DIR-005_Esquiva_Norte_V02.gif", r.Clip.Source);
        Assert.Equal(16, r.Clip.FrameCount);
        Assert.Equal(600, r.Clip.TotalMs);
    }

    [Fact]
    public void EsquivaNoroesteV05Integrada()
    {
        var c = Real();
        var r = c.Resolve("esquiva", Direction8.NO);          // DIR-005 Esquiva Noroeste V05
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-005/DIR-005_Esquiva_Noroeste_V05.gif", r.Clip.Source);
        Assert.Equal(16, r.Clip.FrameCount);
        Assert.Equal(600, r.Clip.TotalMs);
    }

    [Fact]
    public void EsquivaOesteV01Integrada()
    {
        var c = Real();
        var r = c.Resolve("esquiva", Direction8.O);           // DIR-005 Esquiva Oeste V01
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-005/DIR-005_Esquiva_Oeste_V01.gif", r.Clip.Source);
        Assert.Equal(16, r.Clip.FrameCount);
        Assert.Equal(600, r.Clip.TotalMs);
    }

    [Fact]
    public void CaminhadaOesteV01Integrada()
    {
        var c = Real();
        var r = c.Resolve("caminhada", Direction8.O);         // DIR-003 Caminhada Oeste V01
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-003/DIR-003_Caminhada_Oeste_V01.gif", r.Clip.Source);
        Assert.Equal(8, r.Clip.FrameCount);
        Assert.Equal(960, r.Clip.TotalMs);
    }

    [Fact]
    public void CaminhadaSudesteV02Integrada()
    {
        var c = Real();
        var r = c.Resolve("caminhada", Direction8.SE);        // DIR-003 Caminhada Sudeste V02 (Adendo 003)
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal("DIR-003/DIR-003_Caminhada_Sudeste_V02.gif", r.Clip.Source);
        Assert.Equal(8, r.Clip.FrameCount);
        Assert.Equal(880, r.Clip.TotalMs);
    }

    [Theory]   // aprovadas que estavam fora do jogo, integradas na auditoria de 05/12/2026
    [InlineData("parado", Direction8.NO, "DIR-002/DIR-002_Idle_Noroeste_V01.gif", 8, 1200)]
    [InlineData("corrida", Direction8.N, "DIR-004/DIR-004_Corrida_Norte_V02.gif", 12, 720)]
    [InlineData("caminhada", Direction8.S, "DIR-003/DIR-003_Caminhada_Sul_V01.gif", 8, 880)]
    [InlineData("ataque_leve", Direction8.S, "DIR-006/DIR-006_Ataque_Leve_Sul_V01.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.SE, "DIR-006/DIR-006_Ataque_Leve_Sudeste_V01.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.L, "DIR-006/DIR-006_Ataque_Leve_Leste_V02.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.NE, "DIR-006/DIR-006_Ataque_Leve_Nordeste_V02.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.N, "DIR-006/DIR-006_Ataque_Leve_Norte_V02.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.NO, "DIR-006/DIR-006_Ataque_Leve_Noroeste_V03.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.O, "DIR-006/DIR-006_Ataque_Leve_Oeste_V01.gif", 16, 1280)]
    [InlineData("ataque_leve", Direction8.SO, "DIR-006/DIR-006_Ataque_Leve_Sudoeste_V01.gif", 16, 1280)]
    [InlineData("esquiva", Direction8.S, "DIR-005/DIR-005_Esquiva_Sul_V01.gif", 16, 600)]
    [InlineData("esquiva", Direction8.SO, "DIR-005/DIR-005_Esquiva_Sudoeste_V01.gif", 16, 600)]
    [InlineData("caminhada", Direction8.SO, "DIR-003/DIR-003_Caminhada_Sudoeste_V05.gif", 8, 880)]
    [InlineData("caminhada", Direction8.NE, "DIR-003/DIR-003_Caminhada_Nordeste_V01.gif", 8, 880)]
    [InlineData("caminhada", Direction8.N, "DIR-003/DIR-003_Caminhada_Norte_V01.gif", 8, 880)]
    public void AprovadasDaAuditoriaIntegradas(string fam, Direction8 d, string origem, int quadros, int totalMs)
    {
        var r = Real().Resolve(fam, d);
        Assert.False(r.IsFallback);
        Assert.Equal(ClipState.Approved, r.Clip.State);
        Assert.Equal(origem, r.Clip.Source);
        Assert.Equal(quadros, r.Clip.FrameCount);
        Assert.Equal(totalMs, r.Clip.TotalMs);
    }

    [Fact]
    public void FamiliasLocomocaoCompletasNasOitoDirecoes()
    {
        var c = Real();
        foreach (var fam in new[] { "parado", "caminhada", "corrida", "esquiva" })
            foreach (var d in Direction8Extensions.All())
                Assert.False(c.Resolve(fam, d).IsFallback, $"{fam} {d}");
    }

    [Fact]
    public void LocomocaoInteiraAprovadaSemVarianteNemEspelho()
    {
        var c = Real();
        foreach (var fam in new[] { "parado", "caminhada", "corrida", "esquiva" })
            foreach (var d in Direction8Extensions.All())
                Assert.Equal(ClipState.Approved, c.Families[fam].Clips[d].State);
    }

    [Fact]
    public void AtaqueLeveCompletoNasOitoDirecoesSemEspelho()
    {
        // DIR-006 concluída em 06/12/2026: 8 direções genuínas, 16 × 80 ms cada (mesmo tempo de golpe em todas).
        var c = Real();
        foreach (var d in Direction8Extensions.All())
        {
            var clip = c.Families["ataque_leve"].Clips[d];
            Assert.Equal(ClipState.Approved, clip.State);
            Assert.Equal(16, clip.FrameCount);
            Assert.Equal(1280, clip.TotalMs);
        }
    }

    [Fact]
    public void EstadosDoPacoteBatem()
    {
        var c = Real();
        Assert.Equal(ClipState.Variant, c.Families["ataque_pesado"].Clips[Direction8.NO].State);
        Assert.Equal(ClipState.Missing, c.Families["ataque_pesado"].Clips[Direction8.SE].State);
    }

    [Fact]
    public void QuadroPorTempoComLoopESemLoop()
    {
        var clip = Real().Resolve("caminhada", Direction8.L).Clip;
        Assert.Equal(0, clip.FrameAt(0, loop: true));
        Assert.Equal(0, clip.FrameAt(clip.TotalMs, loop: true));             // volta ao início
        Assert.Equal(clip.FrameCount - 1, clip.FrameAt(clip.TotalMs * 5, loop: false)); // para no último
        Assert.Equal(clip.FrameCount - 1, clip.FrameAt(clip.TotalMs - 1, loop: true));
    }

    [Fact]
    public void JsonInvalidoEhRecusado()
    {
        Assert.Throws<FormatException>(() => AnimationCatalog.FromJson("""{"familias":{"x":{"quadro_jogo":[0,10],"pe_jogo":[1,1],"direcoes":{}}}}"""));
        Assert.Throws<FormatException>(() => AnimationCatalog.FromJson("""{"familias":{"x":{"quadro_jogo":[10,10],"pe_jogo":[1,1],"direcoes":{"S":{"estado":"aprovado","quadros":3,"duracoes_ms":[10],"arquivo_jogo":"a.png"}}}}}"""));
    }

    [Fact]
    public void PilotoSulV02EhAlternativaSemSubstituirAOficial()
    {
        var c = Real();
        var s = c.Families["ataque_leve"].Clips[Direction8.S];
        Assert.Equal(ClipState.Approved, s.State);
        Assert.Equal("DIR-006/DIR-006_Ataque_Leve_Sul_V01.gif", s.Source);
        var v2 = Assert.Single(s.Alternatives).Value;
        Assert.Equal(ClipState.Pilot, v2.State);
        Assert.Equal("V02", v2.Variant);
        Assert.Equal("DIR-006/DIR-006_Ataque_Leve_Sul_V02.gif", v2.Source);
        Assert.Equal(16, v2.FrameCount);
        Assert.Equal(1280, v2.TotalMs);
        Assert.Equal("jogo_64/ataque_leve/ataque_leve_S_V02.png", v2.GameFile);
        Assert.Same(s, c.Resolve("ataque_leve", Direction8.S).Clip);
        Assert.Same(v2, c.Resolve("ataque_leve", Direction8.S, "V02").Clip);
        Assert.Same(c.Families["ataque_leve"].Clips[Direction8.SE], c.Resolve("ataque_leve", Direction8.SE, "V02").Clip);
        foreach (var f in c.Families.Values)
            foreach (var clip in f.Clips.Values)
                if (!(f.Id == "ataque_leve" && clip.Direction == Direction8.S)) Assert.Empty(clip.Alternatives);
    }

    [Fact]
    public void AlternativaPrecisaSerPiloto()
    {
        var json = """
        {"familias":{"x":{"quadro_jogo":[10,10],"pe_jogo":[5,9],"direcoes":{"S":{"estado":"aprovado","quadros":1,"duracoes_ms":[80],"arquivo_jogo":"a.png",
          "alternativas":{"V02":{"estado":"aprovado","quadros":1,"duracoes_ms":[80],"arquivo_jogo":"b.png"}}}}}}}
        """;
        Assert.Throws<FormatException>(() => AnimationCatalog.FromJson(json));
    }

    [Theory]
    [InlineData(Direction8.L, "DIR-004/DIR-004_Corrida_Leste_V02.gif")]
    [InlineData(Direction8.NE, "DIR-004/DIR-004_Corrida_Nordeste_V03.gif")]
    [InlineData(Direction8.NO, "DIR-004/DIR-004_Corrida_Noroeste_V03.gif")]
    [InlineData(Direction8.O, "DIR-004/DIR-004_Corrida_Oeste_V02.gif")]
    [InlineData(Direction8.SO, "DIR-004/DIR-004_Corrida_Sudoeste_V02.gif")]
    public void CorridasDoAdendo006IntegradasCom960ms(Direction8 d, string source)
    {
        var clip = Real().Families["corrida"].Clips[d];
        Assert.Equal(ClipState.Approved, clip.State);
        Assert.Equal(source, clip.Source);
        Assert.Equal(12, clip.FrameCount);
        Assert.Equal(960, clip.TotalMs);
    }
}
