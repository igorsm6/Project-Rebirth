using System;
using Rebirth.Domain.Animation;

namespace Rebirth.Domain.Characters;

public enum LocomotionState { Idle, Walk, Run, Dodge, LightAttack, HeavyAttack }

/// <summary>Entrada de um quadro de jogo (já traduzida do teclado/controle).</summary>
public readonly record struct LocomotionInput(float MoveX, float MoveY, bool RunHeld, bool DodgePressed, bool LightPressed, bool HeavyPressed);

/// <summary>Velocidades e regras ajustáveis (o Animation Lab permite mexer nelas para evitar pés deslizando).</summary>
public sealed class LocomotionTuning
{
    public float WalkSpeed { get; set; } = 62f;     // px de jogo por segundo
    public float RunSpeed { get; set; } = 120f;
    public float DodgeDistance { get; set; } = 80f; // distância total da cambalhota
    /// <summary>
    /// Duração da esquiva no jogo (ms). Os GIFs da esquiva duram 1280–1600 ms, lento demais para
    /// uma cambalhota; a animação é tocada mais rápida (todos os quadros, sem pular) para caber aqui.
    /// 0 = usar a duração original do GIF.
    /// </summary>
    public double DodgeDurationMs { get; set; } = 600;
    /// <summary>
    /// Recuperação: a partir desta fração da esquiva (0–1), mover o direcional já sai andando/correndo
    /// e um novo comando já começa, sem esperar a cambalhota terminar. 1 = travar até o fim.
    /// </summary>
    public double DodgeCancelAt { get; set; } = 0.8;
    public float AttackLunge { get; set; } = 6f;    // avanço pequeno durante o golpe (baseline de todos os ataques)
    /// <summary>
    /// Piloto do Adendo 006 (experimental, só no Lab): versão alternativa do ataque leve (ex.: "V02").
    /// null = baseline (animações oficiais). Só vale nas direções que têm essa alternativa (hoje: Sul).
    /// </summary>
    public string? LightAttackPilot { get; set; }
    /// <summary>Avanço real do piloto, em px de jogo (testes: 0, 4, 8). Substitui <see cref="AttackLunge"/> só no clipe piloto.</summary>
    public float PilotLunge { get; set; } = 4f;
    /// <summary>Janela do impulso do piloto, em quadros (1 = primeiro): do início de PilotLungeFromFrame ao fim de PilotLungeToFrame.</summary>
    public int PilotLungeFromFrame { get; set; } = 10;
    public int PilotLungeToFrame { get; set; } = 12;
    public float DeadZone { get; set; } = 0.2f;
    /// <summary>Janela em que um botão apertado durante outra ação fica guardado e sai logo depois (ms).</summary>
    public double InputBufferMs { get; set; } = 300;
}

/// <summary>
/// Máquina de estados do protagonista. Não conhece a Godot: recebe entrada e tempo, devolve
/// estado, direção, deslocamento e qual animação tocar. Ataques duram exatamente o tempo da
/// animação; a esquiva dura <see cref="LocomotionTuning.DodgeDurationMs"/> (a animação toca acelerada,
/// sem pular quadros). A direção fica travada enquanto a ação dura.
/// </summary>
public sealed class Locomotion
{
    private readonly AnimationCatalog _catalog;
    public LocomotionTuning Tuning { get; } = new();

    public LocomotionState State { get; private set; } = LocomotionState.Idle;
    public Direction8 Facing { get; private set; } = Direction8.S;
    /// <summary>Tempo no estado atual, em milissegundos (usado para escolher o quadro).</summary>
    public double StateTimeMs { get; private set; }
    public ResolvedClip Clip { get; private set; }

    private double _actionMs;
    private LocomotionState? _buffered;
    private double _bufferLeftMs;
    private (float x, float y) _actionDir;

    public Locomotion(AnimationCatalog catalog)
    {
        _catalog = catalog;
        Clip = catalog.Resolve(FamilyOf(State), Facing);
    }

    public static string FamilyOf(LocomotionState s) => s switch
    {
        LocomotionState.Idle => "parado",
        LocomotionState.Walk => "caminhada",
        LocomotionState.Run => "corrida",
        LocomotionState.Dodge => "esquiva",
        LocomotionState.LightAttack => "ataque_leve",
        LocomotionState.HeavyAttack => "ataque_pesado",
        _ => "parado",
    };

    public bool InAction => State is LocomotionState.Dodge or LocomotionState.LightAttack or LocomotionState.HeavyAttack;

    /// <summary>Velocidade de reprodução da animação atual (1 = tempo original do GIF).</summary>
    public double PlaybackRate => State == LocomotionState.Dodge && Tuning.DodgeDurationMs > 0
        ? Clip.Clip.TotalMs / Tuning.DodgeDurationMs : 1.0;

    /// <summary>Duração real da ação atual, em ms de jogo.</summary>
    public double ActionDurationMs => Clip.Clip.TotalMs / PlaybackRate;

    /// <summary>Quadro atual da animação (ações não repetem; locomoção repete).</summary>
    public int CurrentFrame => Clip.Clip.FrameAt(StateTimeMs, loop: !InAction);

    public void SetFacing(Direction8 d)
    {
        if (InAction) return;
        Facing = d;
        Clip = _catalog.Resolve(FamilyOf(State), Facing);
    }

    /// <summary>Avança a simulação. Retorna o deslocamento desejado neste quadro (px de jogo).</summary>
    public (float dx, float dy) Step(LocomotionInput input, double deltaSeconds)
    {
        double dtMs = Math.Max(0, deltaSeconds) * 1000.0;
        float len = MathF.Sqrt(input.MoveX * input.MoveX + input.MoveY * input.MoveY);
        bool moving = len >= Tuning.DeadZone;
        float nx = moving ? input.MoveX / Math.Max(1f, len) : 0, ny = moving ? input.MoveY / Math.Max(1f, len) : 0;

        // ---- ação em andamento ----
        if (InAction)
        {
            // guarda o comando apertado durante a ação (o mais recente vale)
            var pressed = input.DodgePressed ? LocomotionState.Dodge : input.HeavyPressed ? LocomotionState.HeavyAttack : input.LightPressed ? LocomotionState.LightAttack : (LocomotionState?)null;
            if (pressed.HasValue) { _buffered = pressed; _bufferLeftMs = Tuning.InputBufferMs; }
            else if (_buffered.HasValue && (_bufferLeftMs -= dtMs) <= 0) _buffered = null;
            double clipMs = dtMs * PlaybackRate;   // tempo no relógio da animação
            StateTimeMs += clipMs;
            double total = Clip.Clip.TotalMs;
            double prevProgress = Math.Clamp(_actionMs / total, 0, 1);
            _actionMs += clipMs;
            double progress = Math.Clamp(_actionMs / total, 0, 1);
            bool canCancel = State == LocomotionState.Dodge && progress >= Tuning.DodgeCancelAt && (moving || _buffered.HasValue);
            if (canCancel) progress = 1;   // entrega o pedacinho final da distância (a curva já desacelerou: ~3%)
            float dist = State switch
            {
                LocomotionState.Dodge => Tuning.DodgeDistance * (float)(Ease(progress) - Ease(prevProgress)),
                _ when Clip.Clip.State == ClipState.Pilot => Tuning.PilotLunge * (float)(PilotLungeCurve(progress) - PilotLungeCurve(prevProgress)),
                _ => Tuning.AttackLunge * (float)(Lunge(progress) - Lunge(prevProgress)),
            };
            var move = (_actionDir.x * dist, _actionDir.y * dist);
            if (_actionMs >= total || canCancel)
            {
                if (moving) Facing = DirectionResolver.FromVector(input.MoveX, input.MoveY, Facing, Tuning.DeadZone);
                if (_buffered.HasValue)
                {
                    var queued = _buffered.Value; _buffered = null;
                    StartAction(queued, queued == LocomotionState.Dodge && moving ? (nx, ny) : Facing.ToVector());
                }
                else Enter(moving ? (input.RunHeld ? LocomotionState.Run : LocomotionState.Walk) : LocomotionState.Idle);
            }
            return move;
        }

        // ---- começar ação ----
        if (moving) Facing = DirectionResolver.FromVector(input.MoveX, input.MoveY, Facing, Tuning.DeadZone);
        if (input.DodgePressed) { StartAction(LocomotionState.Dodge, moving ? (nx, ny) : Facing.ToVector()); return (0, 0); }
        if (input.HeavyPressed) { StartAction(LocomotionState.HeavyAttack, Facing.ToVector()); return (0, 0); }
        if (input.LightPressed) { StartAction(LocomotionState.LightAttack, Facing.ToVector()); return (0, 0); }

        // ---- locomoção ----
        var next = !moving ? LocomotionState.Idle : input.RunHeld ? LocomotionState.Run : LocomotionState.Walk;
        if (next != State) Enter(next);
        else
        {
            StateTimeMs += dtMs;
            var resolved = _catalog.Resolve(FamilyOf(State), Facing);
            if (resolved.Clip != Clip.Clip || resolved.Requested != Clip.Requested) Clip = resolved; // mantém o tempo ao virar
        }
        if (!moving) return (0, 0);
        float speed = State == LocomotionState.Run ? Tuning.RunSpeed : Tuning.WalkSpeed;
        float s = speed * (float)deltaSeconds * Math.Min(1f, len);
        return (nx * s, ny * s);
    }

    private void StartAction(LocomotionState s, (float x, float y) dir)
    {
        float l = MathF.Sqrt(dir.x * dir.x + dir.y * dir.y);
        _actionDir = l > 0.0001f ? (dir.x / l, dir.y / l) : Facing.ToVector();
        if (s == LocomotionState.Dodge) Facing = DirectionResolver.FromVector(_actionDir.x, _actionDir.y, Facing, 0.01f);
        _actionMs = 0;
        _buffered = null;
        Enter(s);
    }

    private void Enter(LocomotionState s)
    {
        State = s;
        StateTimeMs = 0;
        Clip = _catalog.Resolve(FamilyOf(s), Facing, s == LocomotionState.LightAttack ? Tuning.LightAttackPilot : null);
    }

    /// <summary>Força um estado (modo Inspecionar do Lab). Ações ficam em loop até trocar.</summary>
    public void ForceState(LocomotionState s, Direction8 facing)
    {
        Facing = facing;
        _actionMs = 0;
        _actionDir = facing.ToVector();
        Enter(s);
    }

    private static double Ease(double t) => 1 - Math.Pow(1 - t, 2.2);                 // cambalhota: sai rápido, desacelera
    /// <summary>Avanço do piloto: 0 até o início do quadro inicial, 1 no fim do quadro final, suave nas pontas (sem tranco).</summary>
    private double PilotLungeCurve(double t)
    {
        var durs = Clip.Clip.FrameDurationsMs;
        double total = Clip.Clip.TotalMs, a = 0, b = 0;
        int from = Math.Clamp(Tuning.PilotLungeFromFrame, 1, durs.Count), to = Math.Clamp(Tuning.PilotLungeToFrame, from, durs.Count);
        for (int i = 0; i < to; i++) { if (i < from - 1) a += durs[i]; b += durs[i]; }
        double ms = t * total;
        if (ms <= a) return 0;
        if (ms >= b) return 1;
        double u = (ms - a) / (b - a);
        return u * u * (3 - 2 * u);
    }

    private static double Lunge(double t) => t < 0.55 ? 0 : t > 0.8 ? 1 : (t - 0.55) / 0.25; // avança só no impacto
}
