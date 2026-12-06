using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Rebirth.Domain.Animation;

/// <summary>Situação de produção de uma animação numa direção.</summary>
public enum ClipState
{
    Approved,          // aprovada (DIR)
    Variant,           // variante recuperada do backup
    MirroredTemporary, // espelho provisório da direção oposta
    Missing,           // não existe
    Pilot,             // alternativa experimental (piloto); nunca é a animação oficial da direção
}

/// <summary>Uma animação numa direção: tira horizontal de quadros do mesmo tamanho.</summary>
public sealed class AnimationClip
{
    public required string Family { get; init; }
    public required Direction8 Direction { get; init; }
    public required ClipState State { get; init; }
    public required int FrameCount { get; init; }
    public required IReadOnlyList<int> FrameDurationsMs { get; init; }
    public required string GameFile { get; init; }
    public required string HdFile { get; init; }
    public string Source { get; init; } = "";
    /// <summary>Versão da alternativa (ex.: "V02"); vazio na animação oficial da direção.</summary>
    public string Variant { get; init; } = "";
    /// <summary>Alternativas experimentais desta direção, por versão (ex.: piloto "V02"). A oficial continua sendo esta.</summary>
    public IReadOnlyDictionary<string, AnimationClip> Alternatives { get; init; } = new Dictionary<string, AnimationClip>();

    public int TotalMs => FrameDurationsMs.Sum();

    /// <summary>Quadro mostrado depois de <paramref name="elapsedMs"/>; em loop ou parando no último.</summary>
    public int FrameAt(double elapsedMs, bool loop)
    {
        if (FrameCount <= 1 || TotalMs <= 0) return 0;
        double t = loop ? ((elapsedMs % TotalMs) + TotalMs) % TotalMs : Math.Clamp(elapsedMs, 0, TotalMs - 0.001);
        int acc = 0;
        for (int i = 0; i < FrameCount; i++)
        {
            acc += FrameDurationsMs[Math.Min(i, FrameDurationsMs.Count - 1)];
            if (t < acc) return i;
        }
        return FrameCount - 1;
    }
}

/// <summary>Família de animação (parado, caminhada...): mesmo tamanho de quadro e mesmo ponto dos pés em todas as direções.</summary>
public sealed class AnimationFamily
{
    public required string Id { get; init; }
    public required int CellWidth { get; init; }
    public required int CellHeight { get; init; }
    public required int PivotX { get; init; }
    public required int PivotY { get; init; }
    public required int HdCellWidth { get; init; }
    public required int HdCellHeight { get; init; }
    public required int HdPivotX { get; init; }
    public required int HdPivotY { get; init; }
    public required IReadOnlyDictionary<Direction8, AnimationClip> Clips { get; init; }

    public int Available => Clips.Values.Count(c => c.State != ClipState.Missing);
}

/// <summary>Resultado de pedir uma animação: o clipe usado e se foi preciso cair numa direção vizinha.</summary>
public readonly record struct ResolvedClip(AnimationClip Clip, Direction8 Requested, bool IsFallback);

/// <summary>
/// Catálogo de animações de um personagem, lido do JSON gerado pela padronização (sprites.json).
/// Quando uma direção não existe, devolve a direção disponível mais próxima e avisa (IsFallback).
/// </summary>
public sealed class AnimationCatalog
{
    public IReadOnlyDictionary<string, AnimationFamily> Families { get; }
    public int BodyGamePx { get; }
    public int BodyHdPx { get; }

    private AnimationCatalog(IReadOnlyDictionary<string, AnimationFamily> families, int bodyGame, int bodyHd)
    {
        Families = families; BodyGamePx = bodyGame; BodyHdPx = bodyHd;
    }

    public int TotalSlots => Families.Count * 8;
    public int TotalAvailable => Families.Values.Sum(f => f.Available);

    /// <summary>
    /// Clipe da família na direção. Com <paramref name="alternative"/> (ex.: "V02"), usa a alternativa
    /// piloto dessa direção quando ela existe; nas outras direções continua a oficial.
    /// </summary>
    public ResolvedClip Resolve(string family, Direction8 direction, string? alternative = null)
    {
        if (!Families.TryGetValue(family, out var fam))
            throw new KeyNotFoundException($"Família de animação desconhecida: {family}");
        if (fam.Clips.TryGetValue(direction, out var exact) && exact.State != ClipState.Missing)
        {
            if (!string.IsNullOrEmpty(alternative) && exact.Alternatives.TryGetValue(alternative, out var alt))
                return new ResolvedClip(alt, direction, false);
            return new ResolvedClip(exact, direction, false);
        }
        // direção vizinha mais próxima (empate: prefere a do sentido horário, de forma estável)
        var best = fam.Clips.Values
            .Where(c => c.State != ClipState.Missing)
            .OrderBy(c => c.Direction.StepsTo(direction))
            .ThenBy(c => ((int)c.Direction - (int)direction + 8) % 8)
            .FirstOrDefault();
        if (best == null) throw new InvalidOperationException($"A família {family} não tem nenhuma direção disponível.");
        return new ResolvedClip(best, direction, true);
    }

    // ---------- leitura do JSON da padronização ----------
    private sealed class JRoot
    {
        [JsonPropertyName("corpo_mestre_px")] public int BodyMaster { get; set; }
        [JsonPropertyName("corpo_jogo_px")] public int BodyGame { get; set; }
        [JsonPropertyName("corpo_hd_px")] public int BodyHd { get; set; }
        [JsonPropertyName("familias")] public Dictionary<string, JFamily> Families { get; set; } = new();
    }

    private sealed class JFamily
    {
        [JsonPropertyName("quadro_jogo")] public int[] Cell { get; set; } = Array.Empty<int>();
        [JsonPropertyName("pe_jogo")] public int[] Pivot { get; set; } = Array.Empty<int>();
        [JsonPropertyName("quadro_hd")] public int[] HdCell { get; set; } = Array.Empty<int>();
        [JsonPropertyName("pe_hd")] public int[] HdPivot { get; set; } = Array.Empty<int>();
        [JsonPropertyName("direcoes")] public Dictionary<string, JClip> Directions { get; set; } = new();
    }

    private sealed class JClip
    {
        [JsonPropertyName("estado")] public string State { get; set; } = "faltando";
        [JsonPropertyName("origem")] public string? Source { get; set; }
        [JsonPropertyName("quadros")] public int Frames { get; set; }
        [JsonPropertyName("duracoes_ms")] public List<int>? Durations { get; set; }
        [JsonPropertyName("arquivo_jogo")] public string? GameFile { get; set; }
        [JsonPropertyName("arquivo_hd")] public string? HdFile { get; set; }
        [JsonPropertyName("alternativas")] public Dictionary<string, JClip>? Alternatives { get; set; }
    }

    private static ClipState ParseState(string s) => s switch
    {
        "aprovado" => ClipState.Approved,
        "variante" => ClipState.Variant,
        "espelhado_provisorio" => ClipState.MirroredTemporary,
        "piloto" => ClipState.Pilot,
        _ => ClipState.Missing,
    };

    private static Dictionary<string, AnimationClip> ReadAlternatives(string id, Direction8 d, JClip? jc, ClipState official)
    {
        var alts = new Dictionary<string, AnimationClip>();
        if (jc?.Alternatives == null) return alts;
        if (official == ClipState.Missing) throw new FormatException($"{id}/{d}: alternativa sem animação oficial");
        foreach (var (version, ja) in jc.Alternatives)
        {
            if (ParseState(ja.State) != ClipState.Pilot) throw new FormatException($"{id}/{d}/{version}: alternativa precisa ter estado 'piloto'");
            if (ja.Frames <= 0 || ja.Durations == null || ja.Durations.Count != ja.Frames) throw new FormatException($"{id}/{d}/{version}: quadros/durações inválidos");
            if (string.IsNullOrWhiteSpace(ja.GameFile)) throw new FormatException($"{id}/{d}/{version}: arquivo de jogo ausente");
            alts[version] = new AnimationClip
            {
                Family = id, Direction = d, State = ClipState.Pilot, Variant = version,
                FrameCount = ja.Frames, FrameDurationsMs = ja.Durations.Select(x => Math.Max(16, x)).ToArray(),
                GameFile = ja.GameFile!, HdFile = ja.HdFile ?? ja.GameFile!, Source = ja.Source ?? "",
            };
        }
        return alts;
    }

    /// <summary>Lê o JSON e valida: tamanhos positivos, número de quadros igual ao de durações, arquivos informados.</summary>
    public static AnimationCatalog FromJson(string json)
    {
        var root = JsonSerializer.Deserialize<JRoot>(json) ?? throw new FormatException("JSON de animações vazio");
        var families = new Dictionary<string, AnimationFamily>();
        foreach (var (id, jf) in root.Families)
        {
            if (jf.Cell.Length != 2 || jf.Pivot.Length != 2 || jf.Cell[0] <= 0 || jf.Cell[1] <= 0)
                throw new FormatException($"Família {id}: tamanho de quadro inválido");
            var hdCell = jf.HdCell.Length == 2 ? jf.HdCell : jf.Cell;
            var hdPivot = jf.HdPivot.Length == 2 ? jf.HdPivot : jf.Pivot;
            var clips = new Dictionary<Direction8, AnimationClip>();
            foreach (var d in Direction8Extensions.All())
            {
                jf.Directions.TryGetValue(d.Code(), out var jc);
                var state = jc == null ? ClipState.Missing : ParseState(jc.State);
                if (state != ClipState.Missing)
                {
                    if (jc!.Frames <= 0) throw new FormatException($"{id}/{d}: sem quadros");
                    if (jc.Durations == null || jc.Durations.Count != jc.Frames) throw new FormatException($"{id}/{d}: durações não batem com os quadros");
                    if (string.IsNullOrWhiteSpace(jc.GameFile)) throw new FormatException($"{id}/{d}: arquivo de jogo ausente");
                }
                clips[d] = new AnimationClip
                {
                    Family = id,
                    Direction = d,
                    State = state,
                    FrameCount = state == ClipState.Missing ? 0 : jc!.Frames,
                    FrameDurationsMs = state == ClipState.Missing ? Array.Empty<int>() : jc!.Durations!.Select(x => Math.Max(16, x)).ToArray(),
                    GameFile = jc?.GameFile ?? "",
                    HdFile = jc?.HdFile ?? jc?.GameFile ?? "",
                    Source = jc?.Source ?? "",
                    Alternatives = ReadAlternatives(id, d, jc, state),
                };
            }
            families[id] = new AnimationFamily
            {
                Id = id,
                CellWidth = jf.Cell[0], CellHeight = jf.Cell[1], PivotX = jf.Pivot[0], PivotY = jf.Pivot[1],
                HdCellWidth = hdCell[0], HdCellHeight = hdCell[1], HdPivotX = hdPivot[0], HdPivotY = hdPivot[1],
                Clips = clips,
            };
        }
        return new AnimationCatalog(families, root.BodyGame, root.BodyHd);
    }
}
