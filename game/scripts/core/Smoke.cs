using System;
using System.Linq;
using System.Threading.Tasks;
using Godot;
using Rebirth.Domain.Animation;
using Rebirth.Domain.Characters;

namespace Rebirth.Game;

/// <summary>
/// Teste automático do jogo rodando (só age com "-- --smoke=PASTA"). Usado pelo GitHub Actions:
/// joga com entrada simulada, inspeciona todas as famílias, salva prints e confere as texturas.
/// </summary>
public partial class Smoke : Node
{
    private string _dir = "";
    private int _shot, _problems;

    public override void _Ready()
    {
        var arg = OS.GetCmdlineUserArgs().FirstOrDefault(a => a.StartsWith("--smoke="));
        if (arg == null) return;
        _dir = arg.Substring("--smoke=".Length);
        DirAccess.MakeDirRecursiveAbsolute(_dir);
        Run();
    }

    private async Task Wait(double s) => await ToSignal(GetTree().CreateTimer(s), SceneTreeTimer.SignalName.Timeout);

    private async Task Shot(string name)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServer.SignalName.FramePostDraw);
        GetViewport().GetTexture().GetImage().SavePng($"{_dir}/{++_shot:00}_{name}.png");
    }

    private void Check(bool ok, string what)
    {
        if (ok) GD.Print("SMOKE ok   " + what);
        else { _problems++; GD.PrintErr("SMOKE FALHA " + what); }
    }

    private readonly System.Collections.Generic.HashSet<LocomotionState> _seen = new();

    private readonly System.Collections.Generic.HashSet<string> _seenSources = new();

    private async Task Hold(AnimationLab lab, LocomotionInput input, double seconds, string? shotName = null, double shotAt = -1)
    {
        double t = 0; bool shot = false;
        _seen.Clear(); _seenSources.Clear();
        lab.SimulatedInput = input;
        await Wait(0.02);
        // depois do 1º quadro, botões "apertados" viram "segurados" (não repetem a ação)
        lab.SimulatedInput = input with { DodgePressed = false, LightPressed = false, HeavyPressed = false };
        while (t < seconds)
        {
            await Wait(0.05); t += 0.05;
            _seen.Add(lab.Loco.State);
            _seenSources.Add(lab.Loco.Clip.Clip.Source);
            if (shotName != null && !shot && t >= shotAt) { shot = true; await Shot(shotName); }
        }
        lab.SimulatedInput = new LocomotionInput(0, 0, false, false, false, false);
        // espera a ação terminar antes do próximo comando (até 3 s)
        for (int i = 0; i < 60 && lab.Loco.InAction; i++) await Wait(0.05);
    }

    private async void Run()
    {
        try
        {
            await Wait(1.5);
            var lab = GetTree().CurrentScene as AnimationLab;
            Check(lab != null, "Animation Lab abriu");
            if (lab == null) { Finish(); return; }

            var cat = lab.Catalog;
            Check(cat.Families.Count == 6 && cat.TotalAvailable == 46, $"catálogo: {cat.Families.Count} famílias, {cat.TotalAvailable}/48 animações");
            int missingTex = 0;
            foreach (var f in cat.Families.Values)
            foreach (var c in f.Clips.Values.Where(c => c.State != ClipState.Missing))
            {
                var g = ClipView.Load(c.GameFile); var h = ClipView.Load(c.HdFile);
                if (g == null || h == null) { missingTex++; GD.PrintErr($"SMOKE textura ausente {c.GameFile}"); continue; }
                if (g.GetWidth() != f.CellWidth * c.FrameCount || g.GetHeight() != f.CellHeight) { missingTex++; GD.PrintErr($"SMOKE tamanho errado {c.GameFile}"); }
            }
            Check(missingTex == 0, "todas as folhas (64 px e HD) carregam com o tamanho certo");
            await Shot("jogar_parado_sul");

            // ---- modo Jogar ----
            var start = lab.FoxPosition;
            await Hold(lab, new LocomotionInput(1, 0, true, false, false, false), 1.2, "correndo_leste", 0.6);
            Check(lab.FoxPosition.X > start.X + 60, "correu para a direita");
            await Hold(lab, new LocomotionInput(-0.7f, 0.7f, false, false, false, false), 1.0, "andando_sudoeste", 0.6);
            Check(lab.Loco.Facing == Direction8.SO, "virou para Sudoeste");
            await Hold(lab, new LocomotionInput(0, -1, false, false, false, false), 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, true, false, false), 0.9, "esquiva_norte", 0.25);
            Check(_seen.Contains(LocomotionState.Dodge), "esquiva executada");
            Check(System.Math.Abs(lab.LastDodgeMs - lab.Loco.Tuning.DodgeDurationMs) < 60 && System.Math.Abs(lab.LastDodgePx - lab.Loco.Tuning.DodgeDistance) < 3,
                  $"esquiva medida na Godot: {lab.LastDodgeMs:0} ms, {lab.LastDodgePx:0} px (alvo {lab.Loco.Tuning.DodgeDurationMs:0} ms, {lab.Loco.Tuning.DodgeDistance:0} px)");
            await Hold(lab, new LocomotionInput(0, 0, false, false, true, false), 1.2, "ataque_leve_norte", 0.45);
            Check(_seen.Contains(LocomotionState.LightAttack), "ataque leve executado");
            await Hold(lab, new LocomotionInput(1, 0, false, false, false, false), 0.3);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, true), 1.6, "ataque_pesado_leste", 0.9);
            Check(_seen.Contains(LocomotionState.HeavyAttack), "ataque pesado executado");
            Check(lab.Loco.State == LocomotionState.Idle, "voltou a ficar parado depois do ataque");
            // corrida Sudeste (DIR-004 V01) -> parado
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, true, false, false, false), 0.9, "correndo_sudeste", 0.5);
            Check(lab.Loco.Facing == Direction8.SE && lab.Loco.Clip.Clip.State == ClipState.Approved, "corrida Sudeste usa a animação nova (não o espelho)");
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // QA-LAB-002: transição Idle Leste -> Caminhada Leste (V01) -> Corrida Leste
            await Hold(lab, new LocomotionInput(-1, 0, false, false, false, false), 0.2);
            await Hold(lab, new LocomotionInput(1, 0, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.6, "transicao_L_1_parado", 0.5);
            await Hold(lab, new LocomotionInput(1, 0, false, false, false, false), 0.7, "transicao_L_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Leste_V01"), "caminhada Leste usa a V01");
            await Hold(lab, new LocomotionInput(1, 0, true, false, false, false), 0.6, "transicao_L_3_corrida", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // esquiva Sudeste V03 em jogo: Sul -> Sudeste -> Leste (começa longe das bordas do campo)
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.3f, Ground.Height * 0.3f));
            foreach (var (x, y, nome) in new[] { (0f, 1f, "sul"), (0.7f, 0.7f, "sudeste"), (1f, 0f, "leste"), (0.7f, -0.7f, "nordeste"), (0f, -1f, "norte"), (-0.7f, -0.7f, "noroeste"), (-1f, 0f, "oeste"), (-0.7f, 0.7f, "sudoeste") })
            {
                await Hold(lab, new LocomotionInput(x, y, false, false, false, false), 0.15);
                await Hold(lab, new LocomotionInput(x, y, false, true, false, false), 0.05);
                await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.75, $"esquiva_{nome}", 0.2);
            }
            Check(System.Math.Abs(lab.LastDodgeMs - 600) < 60 && System.Math.Abs(lab.LastDodgePx - 80) < 3,
                  $"esquivas S/SE/L/NE/N/NO/O/SO em sequência: última {lab.LastDodgeMs:0} ms, {lab.LastDodgePx:0} px");
            // caminhada Sudeste (DIR-003 V02): parado SE -> caminhada SE -> corrida SE; depois caminhada S -> SE -> L
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.25f, Ground.Height * 0.25f));
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.5, "transicao_SE_1_parado", 0.4);
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, false, false, false, false), 0.7, "transicao_SE_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Sudeste_V02"), "caminhada Sudeste usa a V02");
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, true, false, false, false), 0.6, "transicao_SE_3_corrida", 0.4);
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.3f, Ground.Height * 0.3f));
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.5, "caminhada_giro_1_sul", 0.4);
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, false, false, false, false), 0.5, "caminhada_giro_2_sudeste", 0.4);
            await Hold(lab, new LocomotionInput(1, 0, false, false, false, false), 0.5, "caminhada_giro_3_leste", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // caminhada Sudoeste (DIR-003 V05): parado SO -> caminhada SO -> corrida SO; giro S -> SO -> O
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.75f, Ground.Height * 0.25f));
            await Hold(lab, new LocomotionInput(-0.7f, 0.7f, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.5, "transicao_SO_1_parado", 0.4);
            await Hold(lab, new LocomotionInput(-0.7f, 0.7f, false, false, false, false), 0.7, "transicao_SO_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Sudoeste_V05"), "caminhada Sudoeste usa a V05");
            await Hold(lab, new LocomotionInput(-0.7f, 0.7f, true, false, false, false), 0.6, "transicao_SO_3_corrida", 0.4);
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.7f, Ground.Height * 0.3f));
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.5, "caminhada_giro_SO_1_sul", 0.4);
            await Hold(lab, new LocomotionInput(-0.7f, 0.7f, false, false, false, false), 0.5, "caminhada_giro_SO_2_sudoeste", 0.4);
            await Hold(lab, new LocomotionInput(-1, 0, false, false, false, false), 0.5, "caminhada_giro_SO_3_oeste", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // caminhada Nordeste (DIR-003 V01): parado NE -> caminhada NE -> corrida NE; giro N -> NE -> L
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.25f, Ground.Height * 0.75f));
            await Hold(lab, new LocomotionInput(0.7f, -0.7f, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.5, "transicao_NE_1_parado", 0.4);
            await Hold(lab, new LocomotionInput(0.7f, -0.7f, false, false, false, false), 0.7, "transicao_NE_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Nordeste_V01"), "caminhada Nordeste usa a V01");
            await Hold(lab, new LocomotionInput(0.7f, -0.7f, true, false, false, false), 0.6, "transicao_NE_3_corrida", 0.4);
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.3f, Ground.Height * 0.7f));
            await Hold(lab, new LocomotionInput(0, -1, false, false, false, false), 0.5, "caminhada_giro_NE_1_norte", 0.4);
            await Hold(lab, new LocomotionInput(0.7f, -0.7f, false, false, false, false), 0.5, "caminhada_giro_NE_2_nordeste", 0.4);
            await Hold(lab, new LocomotionInput(1, 0, false, false, false, false), 0.5, "caminhada_giro_NE_3_leste", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // caminhada Norte (DIR-003 V01): parado N -> caminhada N -> corrida N; giro NO -> N -> NE
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.8f));
            await Hold(lab, new LocomotionInput(0, -1, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.5, "transicao_N_1_parado", 0.4);
            await Hold(lab, new LocomotionInput(0, -1, false, false, false, false), 0.7, "transicao_N_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Norte_V01"), "caminhada Norte usa a V01");
            await Hold(lab, new LocomotionInput(0, -1, true, false, false, false), 0.6, "transicao_N_3_corrida", 0.4);
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.8f));
            await Hold(lab, new LocomotionInput(-0.7f, -0.7f, false, false, false, false), 0.5, "caminhada_giro_N_1_noroeste", 0.4);
            await Hold(lab, new LocomotionInput(0, -1, false, false, false, false), 0.5, "caminhada_giro_N_2_norte", 0.4);
            await Hold(lab, new LocomotionInput(0.7f, -0.7f, false, false, false, false), 0.5, "caminhada_giro_N_3_nordeste", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // ataque leve Sul em jogo: idle S -> golpe -> idle S
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.4f));
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            await Hold(lab, new LocomotionInput(0, 0, false, false, true, false), 1.1, "ataque_leve_S_golpe", 0.8);
            Check(_seen.Contains(LocomotionState.LightAttack) && _seenSources.Contains("DIR-006/DIR-006_Ataque_Leve_Sul_V01.gif"), "ataque leve Sul usa a V01");
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3, "ataque_leve_S_recuperacao", 0.25);
            Check(lab.Loco.State == LocomotionState.Idle && lab.Loco.Facing == Direction8.S, "ataque leve Sul recupera para o Idle Sul");
            // ataques leves nas outras 7 direções em jogo: golpe e volta ao idle da mesma direção
            foreach (var (x, y, dir, origem) in new[] { (0.7f, 0.7f, Direction8.SE, "Sudeste_V01"), (1f, 0f, Direction8.L, "Leste_V02"), (0.7f, -0.7f, Direction8.NE, "Nordeste_V02"), (0f, -1f, Direction8.N, "Norte_V02"), (-0.7f, -0.7f, Direction8.NO, "Noroeste_V03"), (-1f, 0f, Direction8.O, "Oeste_V01"), (-0.7f, 0.7f, Direction8.SO, "Sudoeste_V01") })
            {
                lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.5f));
                await Hold(lab, new LocomotionInput(x, y, false, false, false, false), 0.1);
                await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.2);
                await Hold(lab, new LocomotionInput(0, 0, false, false, true, false), 1.1, $"ataque_leve_{dir.Code()}_golpe", 0.8);
                Check(_seenSources.Contains($"DIR-006/DIR-006_Ataque_Leve_{origem}.gif"), $"ataque leve {dir.Code()} usa a {origem.Replace('_', ' ')}");
                await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
                Check(lab.Loco.State == LocomotionState.Idle && lab.Loco.Facing == dir, $"ataque leve {dir.Code()} recupera para o idle {dir.Code()}");
            }
            // ---------- Adendo 006 ----------
            // corridas L V02, NE V03, NO V03, O V02, SO V02 em jogo
            foreach (var (x, y, dir, origem) in new[] { (1f, 0f, Direction8.L, "Corrida_Leste_V02"), (0.7f, -0.7f, Direction8.NE, "Corrida_Nordeste_V03"), (-0.7f, -0.7f, Direction8.NO, "Corrida_Noroeste_V03"), (-1f, 0f, Direction8.O, "Corrida_Oeste_V02"), (-0.7f, 0.7f, Direction8.SO, "Corrida_Sudoeste_V02") })
            {
                lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.5f));
                await Hold(lab, new LocomotionInput(x, y, true, false, false, false), 0.7, $"adendo006_corrida_{dir.Code()}", 0.45);
                Check(lab.Loco.State == LocomotionState.Run && _seenSources.Contains($"DIR-004/DIR-004_{origem}.gif"), $"corrida {dir.Code()} usa a {origem.Replace("Corrida_", "").Replace('_', ' ')}");
                await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            }
            // esquiva 600 / 800 / 923 ms: duração real e 80 px (sem cancelamento)
            foreach (var ms in AnimationLab.DodgePresetsMs)
            {
                lab.SetDodgePreset(ms);
                lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.3f));
                await Hold(lab, new LocomotionInput(0, 0, false, true, false, false), ms / 1000.0 + 0.1, $"adendo006_esquiva_{ms}ms", ms / 2000.0);
                Check(System.Math.Abs(lab.LastDodgeMs - ms) < 60 && System.Math.Abs(lab.LastDodgePx - 80) < 3,
                      $"esquiva {ms} ms medida na Godot: {lab.LastDodgeMs:0} ms, {lab.LastDodgePx:0.0} px");
            }
            lab.SetDodgePreset(600);
            // piloto ataque leve Sul: V01 6 px (controle) e V02 0/4/8 px reais
            foreach (var (opt, px, origem) in new[] { (0, 6f, "Sul_V01"), (1, 0f, "Sul_V02"), (2, 4f, "Sul_V02"), (3, 8f, "Sul_V02") })
            {
                lab.SetAttackPilot(opt);
                lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.3f));
                await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.1);
                await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.2);
                var antes = lab.FoxPosition;
                await Hold(lab, new LocomotionInput(0, 0, false, false, true, false), 1.4, $"adendo006_ataque_S_{origem}_{px:0}px_golpe", 0.85);
                var depois = lab.FoxPosition;
                Check(lab.LastAttackSource == $"DIR-006/DIR-006_Ataque_Leve_{origem}.gif", $"piloto opção {opt}: usa {origem.Replace('_', ' ')}");
                Check(System.Math.Abs(lab.LastAttackMs - 1280) < 60 && System.Math.Abs(lab.LastAttackPx - px) < 0.6 && System.Math.Abs(depois.X - antes.X) < 0.01 && depois.Y >= antes.Y,
                      $"piloto opção {opt}: {lab.LastAttackMs:0} ms, avançou {lab.LastAttackPx:0.00} px para o Sul (alvo {px:0}) e ficou lá");
                Check(lab.Loco.State == LocomotionState.Idle && lab.Loco.Facing == Direction8.S, $"piloto opção {opt}: recupera para o Idle Sul");
            }
            // piloto só muda o Sul: Sudeste com o piloto ligado continua V01 com 6 px
            lab.SetAttackPilot(3);
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.3f));
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.2);
            await Hold(lab, new LocomotionInput(0, 0, false, false, true, false), 1.4);
            Check(lab.LastAttackSource.Contains("Sudeste_V01") && System.Math.Abs(lab.LastAttackPx - 6) < 0.6, $"piloto ligado não mexe no Sudeste: {lab.LastAttackSource}, {lab.LastAttackPx:0.00} px");
            // colisão: parede de teste 5 px à frente dos pés — o avanço de 8 px e a esquiva param nela
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.2);
            lab.SetTestWall(true);
            var p0 = lab.FoxPosition;
            await Hold(lab, new LocomotionInput(0, 0, false, false, true, false), 1.4, "adendo006_ataque_S_V02_8px_parede", 1.2);
            Check(lab.LastAttackPx > 4 && lab.LastAttackPx < 5.1 && lab.FoxPosition.Y < p0.Y + 5, $"avanço de 8 px para na parede: andou {lab.LastAttackPx:0.00} px");
            await Hold(lab, new LocomotionInput(0, 0, false, true, false, false), 0.7);
            Check(lab.FoxPosition.Y < p0.Y + 5 && System.Math.Abs(lab.FoxPosition.X - p0.X) < 0.01, "esquiva para a parede não atravessa");
            lab.SetTestWall(false);
            lab.SetAttackPilot(0);

            // Corrida Norte V02 (substitui a V01) e Caminhada Sul V01: parado S -> caminhada S -> corrida S; giro SO -> S -> SE
            await Hold(lab, new LocomotionInput(0, -1, true, false, false, false), 0.5, "corrida_N_V02", 0.4);
            Check(lab.Loco.State == LocomotionState.Run && lab.Loco.Clip.Clip.Source.Contains("Corrida_Norte_V02"), "corrida Norte usa a V02");
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.2f));
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.5, "transicao_S_1_parado", 0.4);
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.7, "transicao_S_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Sul_V01"), "caminhada Sul usa a V01");
            await Hold(lab, new LocomotionInput(0, 1, true, false, false, false), 0.6, "transicao_S_3_corrida", 0.4);
            lab.PlaceFox(new Godot.Vector2(Ground.Width * 0.5f, Ground.Height * 0.2f));
            await Hold(lab, new LocomotionInput(-0.7f, 0.7f, false, false, false, false), 0.5, "caminhada_giro_S_1_sudoeste", 0.4);
            await Hold(lab, new LocomotionInput(0, 1, false, false, false, false), 0.5, "caminhada_giro_S_2_sul", 0.4);
            await Hold(lab, new LocomotionInput(0.7f, 0.7f, false, false, false, false), 0.5, "caminhada_giro_S_3_sudeste", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // caminhada Oeste (DIR-003 V01): parado O -> caminhada O -> corrida O
            await Hold(lab, new LocomotionInput(-1, 0, false, false, false, false), 0.1);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.5, "transicao_O_1_parado", 0.4);
            await Hold(lab, new LocomotionInput(-1, 0, false, false, false, false), 0.7, "transicao_O_2_caminhada", 0.5);
            Check(lab.Loco.State == LocomotionState.Walk && lab.Loco.Clip.Clip.Source.Contains("Caminhada_Oeste_V01"), "caminhada Oeste usa a V01");
            await Hold(lab, new LocomotionInput(-1, 0, true, false, false, false), 0.6, "transicao_O_3_corrida", 0.4);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // caminhada Noroeste (DIR-003 V02)
            await Hold(lab, new LocomotionInput(-0.7f, -0.7f, false, false, false, false), 0.8, "andando_noroeste", 0.5);
            Check(lab.Loco.Facing == Direction8.NO && lab.Loco.Clip.Clip.State == ClipState.Approved, "caminhada Noroeste usa a V02 (não o espelho)");
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.3);
            // caminhada Nordeste -> parado Nordeste (DIR-002 Idle Nordeste V01)
            await Hold(lab, new LocomotionInput(0.7f, -0.7f, false, false, false, false), 0.8, "andando_nordeste", 0.5);
            await Hold(lab, new LocomotionInput(0, 0, false, false, false, false), 0.6, "parado_nordeste", 0.5);
            Check(lab.Loco.State == LocomotionState.Idle && lab.Loco.Facing == Direction8.NE && !lab.Loco.Clip.IsFallback,
                  "caminhada NE termina no parado NE sem fallback");

            // ---- modo Inspecionar ----
            lab.SetMode(AnimationLab.LabMode.Inspect);
            lab.SetToggles(grid: true, feet: true, cell: true, hd: true);
            foreach (var fam in cat.Families.Keys)
            {
                lab.SelectInspect(fam, Direction8.SE);
                await Wait(0.45);
                await Shot($"inspecionar_{fam}_SE");
            }
            foreach (var d in new[] { Direction8.N, Direction8.NE, Direction8.L, Direction8.O })
            {
                lab.SelectInspect("parado", d);
                await Wait(0.45);
                await Shot($"inspecionar_parado_{d.Code()}");
            }
            foreach (var d in new[] { Direction8.NO, Direction8.L, Direction8.O, Direction8.SE, Direction8.SO })
            {
                lab.SelectInspect("caminhada", d);
                await Wait(0.45);
                await Shot($"inspecionar_caminhada_{d.Code()}");
            }
            foreach (var d in new[] { Direction8.L, Direction8.SE, Direction8.S })
            {
                lab.SelectInspect("corrida", d);
                await Wait(0.45);
                await Shot($"inspecionar_corrida_{d.Code()}");
            }
            // aprovadas integradas na auditoria: parado NO, corrida N, esquiva S e SO
            foreach (var (fam, d) in new[] { ("parado", Direction8.NO), ("corrida", Direction8.N), ("esquiva", Direction8.S), ("esquiva", Direction8.SO) })
            {
                lab.SelectInspect(fam, d);
                await Wait(0.45);
                await Shot($"inspecionar_{fam}_{d.Code()}");
                Check(!lab.Catalog.Resolve(fam, d).IsFallback, $"{fam} {d.Code()} integrada (sem fallback)");
            }
            // Adendo 006: quadros do piloto Sul V02 (impulso 10–12) e das corridas novas
            lab.SetAttackPilot(2);
            lab.SelectInspect("ataque_leve", Direction8.S);
            foreach (var q in new[] { 1, 9, 10, 11, 12, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_ataque_leve_S_V02_quadro{q:00}");
            }
            lab.Resume();
            lab.SetAttackPilot(0);
            foreach (var (d, qs) in new[] { (Direction8.L, new[] { 4, 5 }), (Direction8.NE, new[] { 2, 4, 8 }), (Direction8.NO, new[] { 1, 7 }), (Direction8.O, new[] { 1, 5, 9 }), (Direction8.SO, new[] { 1, 5, 10, 11 }) })
            {
                lab.SelectInspect("corrida", d);
                foreach (var q in qs)
                {
                    lab.ShowFrame(q);
                    await Wait(0.2);
                    await Shot($"inspecionar_corrida_{d.Code()}_quadro{q:00}");
                }
                lab.Resume();
            }
            lab.SelectInspect("ataque_pesado", Direction8.SE);
            await Wait(0.3);
            await Shot("inspecionar_ataque_pesado_SE_faltando");
            // DIR-005 Esquiva Sudeste V03: quadros 10 e 11 (correções da V02/V03)
            lab.SelectInspect("esquiva", Direction8.SE);
            foreach (var q in new[] { 10, 11, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.25);
                await Shot($"inspecionar_esquiva_SE_quadro{q:00}");
            }
            // DIR-006 Ataque Leve Sul V01: transições 5→6 e 10→11, espada passando da base dos pés (12/13), recuperação (16)
            lab.SelectInspect("ataque_leve", Direction8.S);
            foreach (var q in new[] { 5, 6, 10, 11, 12, 13, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_ataque_leve_S_quadro{q:00}");
            }
            lab.Resume();
            // DIR-006 Ataque Leve Noroeste V03: espada contínua em 5–6, passagem atrás da cabeça em 9–12 e retorno (16)
            lab.SelectInspect("ataque_leve", Direction8.NO);
            foreach (var q in new[] { 1, 5, 6, 9, 10, 11, 12, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_ataque_leve_NO_quadro{q:00}");
            }
            lab.Resume();
            // DIR-006 Ataque Leve Norte V02 e Nordeste V02: pés plantados na preparação/golpe (7–11) e volta ao idle (16)
            foreach (var d in new[] { Direction8.N, Direction8.NE })
            {
                lab.SelectInspect("ataque_leve", d);
                foreach (var q in new[] { 7, 9, 11, 16 })
                {
                    lab.ShowFrame(q);
                    await Wait(0.2);
                    await Shot($"inspecionar_ataque_leve_{d.Code()}_quadro{q:00}");
                }
                lab.Resume();
            }
            // Corrida Norte V02: quadros 11, 12 e 1 (emenda do loop)
            lab.SelectInspect("corrida", Direction8.N);
            foreach (var q in new[] { 11, 12, 1 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_corrida_N_V02_quadro{q:00}");
            }
            lab.Resume();
            // DIR-005 Esquiva Oeste V01: quadros 1, 8, 9, 10 e 16 (fluidez 8–9, centralização)
            lab.SelectInspect("esquiva", Direction8.O);
            foreach (var q in new[] { 1, 8, 9, 10, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_esquiva_O_quadro{q:00}");
            }
            // DIR-005 Esquiva Noroeste V05: quadros 1, 7–10 e 16 (fluidez 8–9, cauda/quadril, centro inicial × final)
            lab.SelectInspect("esquiva", Direction8.NO);
            foreach (var q in new[] { 1, 7, 8, 9, 10, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_esquiva_NO_quadro{q:00}");
            }
            // DIR-005 Esquiva Norte V02: cauda (7), fluidez (8–10), orientação (11–14), pés finais (16)
            lab.SelectInspect("esquiva", Direction8.N);
            foreach (var q in new[] { 1, 7, 8, 9, 10, 11, 12, 13, 14, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.2);
                await Shot($"inspecionar_esquiva_N_quadro{q:00}");
            }
            // DIR-005 Esquiva Nordeste V03: quadros 7 a 10 (fluidez da cambalhota)
            lab.SelectInspect("esquiva", Direction8.NE);
            foreach (var q in new[] { 7, 8, 9, 10 })
            {
                lab.ShowFrame(q);
                await Wait(0.25);
                await Shot($"inspecionar_esquiva_NE_quadro{q:00}");
            }
            // DIR-005 Esquiva Leste V02: quadro 8 (cauda duplicada corrigida)
            lab.SelectInspect("esquiva", Direction8.L);
            foreach (var q in new[] { 1, 8, 16 })
            {
                lab.ShowFrame(q);
                await Wait(0.25);
                await Shot($"inspecionar_esquiva_L_quadro{q:00}");
            }
            lab.Resume();
            lab.SelectInspect("esquiva", Direction8.SO);
            await Wait(0.6);
            await Shot("inspecionar_esquiva_SO_espelho");
            lab.SetToggles(grid: false, feet: false, cell: false, hd: false);
            lab.SelectInspect("caminhada", Direction8.L);
            await Wait(0.4);
            await Shot("inspecionar_caminhada_L_limpo");
        }
        catch (Exception e)
        {
            _problems++;
            GD.PrintErr("SMOKE EXCEÇÃO " + e);
        }
        Finish();
    }

    private void Finish()
    {
        GD.Print(_problems == 0 ? "SMOKE RESULTADO: tudo certo" : $"SMOKE RESULTADO: {_problems} problema(s)");
        GetTree().Quit(_problems == 0 ? 0 : 1);
    }
}
