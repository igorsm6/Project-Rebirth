using System;
using System.Linq;
using Godot;
using Rebirth.Domain.Animation;
using Rebirth.Domain.Characters;

namespace Rebirth.Game;

/// <summary>
/// Animation Lab (D02): a raposa num pedaço do Vale para validar as animações dentro do motor.
/// Modo Jogar: controle normal (andar, correr, esquivar, atacar). Modo Inspecionar: qualquer
/// animação/direção, pausa, quadro a quadro, velocidade, grade, pés e comparação 64 px × HD.
/// </summary>
public partial class AnimationLab : Node2D
{
    public enum LabMode { Play, Inspect }

    public AnimationCatalog Catalog { get; private set; } = null!;
    public Locomotion Loco { get; private set; } = null!;
    public LabMode Mode { get; private set; } = LabMode.Play;
    public Vector2 FoxPosition => _fox.Position;
    /// <summary>Teste automático: recoloca a raposa num ponto do campo.</summary>
    public void PlaceFox(Vector2 p) => _fox.Position = p;

    private Ground _ground = null!;
    private Node2D _foxRoot = null!;
    private ClipView _fox = null!;
    private Camera2D _cam = null!;
    private const float Zoom = 2f;
    private const int PanelW = 390;

    // inspeção
    private string _insFamily = "parado";
    private Direction8 _insDir = Direction8.S;
    private double _insTimeMs;
    private bool _paused;
    private double _speed = 1.0;

    // interface
    private Label _title = null!, _stateLabel = null!, _clipLabel = null!, _frameLabel = null!, _warn = null!, _help = null!;
    private Control _inspectBox = null!, _playBox = null!;
    private OptionButton _familyPick = null!;
    private Button _modePlay = null!, _modeInspect = null!, _pauseBtn = null!;
    private CheckBox _chkGrid = null!, _chkFeet = null!, _chkCell = null!, _chkHd = null!;
    private StatusMatrix _matrix = null!;
    private PanelContainer _hdPanel = null!;
    private ClipView _hdView = null!, _gameView = null!;
    private Label _hdLabel = null!;
    private HSlider _walk = null!, _run = null!, _dodge = null!;
    private Label _walkV = null!, _runV = null!, _dodgeV = null!, _dodgeStats = null!;
    private HSlider _dodgeDur = null!;
    // medição da esquiva (QA-LAB-001): tempo real, distância, FPS
    private bool _wasDodging; private double _dodgeT; private Vector2 _dodgeFrom; private int _dodgeFrames;
    public double LastDodgeMs { get; private set; }
    public float LastDodgePx { get; private set; }
    // medição do ataque leve (Adendo 006): duração e avanço real
    private bool _wasAttacking; private double _atkT; private Vector2 _atkFrom; private Label _atkStats = null!;
    public double LastAttackMs { get; private set; }
    public float LastAttackPx { get; private set; }
    public string LastAttackSource { get; private set; } = "";
    // Adendo 006: presets da esquiva (1,00× / 0,75× / 0,65× da velocidade atual) e piloto do ataque leve Sul
    public static readonly int[] DodgePresetsMs = { 600, 800, 923 };
    private Label _pilotLabel = null!;
    private TestWall _wall = null!;
    private CheckBox _chkWall = null!;
    public static readonly Vector2 StartPos = new(Ground.Width / 2f, Ground.Height / 2f - 20);

    /// <summary>Entrada simulada (usada pelo teste automático). Quando presente, substitui o teclado.</summary>
    public LocomotionInput? SimulatedInput;

    public override void _Ready()
    {
        Catalog = AnimationCatalog.FromJson(FileAccess.GetFileAsString("res://content/animations/fox.json"));
        Loco = new Locomotion(Catalog);

        _ground = new Ground();
        AddChild(_ground);
        _foxRoot = new Node2D { YSortEnabled = true };
        AddChild(_foxRoot);
        _wall = new TestWall { Position = StartPos + new Vector2(0, 5), Visible = false };   // a 5 px dos pés: o avanço de 8 px para nela
        _foxRoot.AddChild(_wall);
        _fox = new ClipView { Position = StartPos };
        _fox.AddChild(new FoxShadow());
        _foxRoot.AddChild(_fox);

        _cam = new Camera2D { Zoom = new Vector2(Zoom, Zoom), PositionSmoothingEnabled = true, PositionSmoothingSpeed = 7, Offset = new Vector2(PanelW / 2f / Zoom, -18) };
        AddChild(_cam);
        _cam.MakeCurrent();
        _cam.Position = _fox.Position;
        _cam.CallDeferred(Camera2D.MethodName.ResetSmoothing);

        BuildUi();
        SetMode(LabMode.Play);
    }

    // ================= interface =================
    private void BuildUi()
    {
        var layer = new CanvasLayer { Layer = 10 };
        AddChild(layer);
        var root = new Control { Theme = UiTheme.Theme, MouseFilter = Control.MouseFilterEnum.Ignore };
        root.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        layer.AddChild(root);

        // ---- aviso sobre a animação atual (topo da área do mundo) ----
        _warn = UiTheme.Label("", 16, UiTheme.Espelho, bold: true);
        _warn.HorizontalAlignment = HorizontalAlignment.Center;
        _warn.SetAnchorsPreset(Control.LayoutPreset.TopWide);
        _warn.OffsetLeft = 20; _warn.OffsetRight = -PanelW - 20; _warn.OffsetTop = 14; _warn.OffsetBottom = 60;
        _warn.AddThemeConstantOverride("outline_size", 6);
        _warn.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.85f));
        root.AddChild(_warn);

        // ---- painel da direita ----
        var panel = new PanelContainer();
        panel.SetAnchorsPreset(Control.LayoutPreset.RightWide);
        panel.OffsetLeft = -PanelW; panel.OffsetRight = -8; panel.OffsetTop = 8; panel.OffsetBottom = -8;
        root.AddChild(panel);
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        panel.AddChild(scroll);
        var box = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        scroll.AddChild(box);

        _title = UiTheme.Label("Animation Lab", 22, UiTheme.Ouro, bold: true);
        box.AddChild(_title);
        box.AddChild(UiTheme.Label("Raposa · referência DIR-001 V02", 13, UiTheme.VerdeRenascimento));

        var modes = new HBoxContainer();
        _modePlay = UiTheme.Btn("Jogar", () => SetMode(LabMode.Play), 120);
        _modeInspect = UiTheme.Btn("Inspecionar", () => SetMode(LabMode.Inspect), 120);
        modes.AddChild(_modePlay); modes.AddChild(_modeInspect);
        box.AddChild(modes);

        _stateLabel = UiTheme.Label("", 15, UiTheme.Marfim, bold: true); box.AddChild(_stateLabel);
        _clipLabel = UiTheme.Label("", 13); box.AddChild(_clipLabel);
        _frameLabel = UiTheme.Label("", 13, UiTheme.Ouro); box.AddChild(_frameLabel);

        // modo jogar: velocidades
        _playBox = new VBoxContainer();
        box.AddChild(_playBox);
        _playBox.AddChild(UiTheme.Label("Velocidades (para os pés não deslizarem)", 13, UiTheme.VerdeRenascimento));
        _playBox.AddChild(SliderRow("Caminhada", 20, 140, Loco.Tuning.WalkSpeed, v => Loco.Tuning.WalkSpeed = (float)v, out _walk, out _walkV));
        _playBox.AddChild(SliderRow("Corrida", 40, 260, Loco.Tuning.RunSpeed, v => Loco.Tuning.RunSpeed = (float)v, out _run, out _runV));
        _playBox.AddChild(SliderRow("Esquiva", 0, 160, Loco.Tuning.DodgeDistance, v => Loco.Tuning.DodgeDistance = (float)v, out _dodge, out _dodgeV, "px"));
        _playBox.AddChild(SliderRow("Duração", 300, 1600, Loco.Tuning.DodgeDurationMs, v => Loco.Tuning.DodgeDurationMs = v, out _dodgeDur, out _, "ms"));
        _playBox.AddChild(UiTheme.Label("Teste da esquiva (Adendo 006): 1 = 0,60 s atual · 2 = 0,80 s (0,75×) · 3 = 0,923 s (0,65×)", 12, UiTheme.Marfim));
        var presets = new HBoxContainer();
        for (int k = 0; k < DodgePresetsMs.Length; k++)
        {
            int v = DodgePresetsMs[k];
            presets.AddChild(UiTheme.Btn($"{k + 1}: {v / 1000.0:0.00#} s", () => SetDodgePreset(v)));
        }
        _playBox.AddChild(presets);
        _dodgeStats = UiTheme.Label("Última esquiva: —", 13, UiTheme.Marfim);
        _playBox.AddChild(_dodgeStats);

        // Adendo 006: piloto do ataque leve Sul (V01 é o controle; V02 com avanço real)
        _playBox.AddChild(UiTheme.Label("Piloto ataque leve Sul (Adendo 006)", 13, UiTheme.VerdeRenascimento));
        var pilots = new GridContainer { Columns = 2 };
        string[] names = { "4: V01 · 6 px (atual)", "5: V02 · 0 px", "6: V02 · 4 px", "7: V02 · 8 px" };
        for (int k = 0; k < 4; k++) { int kk = k; pilots.AddChild(UiTheme.Btn(names[k], () => SetAttackPilot(kk), 170)); }
        _playBox.AddChild(pilots);
        _pilotLabel = UiTheme.Label("", 12, UiTheme.Piloto);
        _playBox.AddChild(_pilotLabel);
        _atkStats = UiTheme.Label("Último ataque leve: —", 13, UiTheme.Marfim);
        _playBox.AddChild(_atkStats);
        _chkWall = Check("Parede de teste logo abaixo da raposa (colisão)", on => { _wall.Visible = on; if (on) _fox.Position = StartPos; });
        _playBox.AddChild(_chkWall);
        SetAttackPilot(0);

        // modo inspecionar
        _inspectBox = new VBoxContainer();
        box.AddChild(_inspectBox);
        _familyPick = new OptionButton { FocusMode = Control.FocusModeEnum.None };
        foreach (var f in Catalog.Families.Keys) _familyPick.AddItem(FamilyName(f));
        _familyPick.ItemSelected += i => SelectInspect(Catalog.Families.Keys.ElementAt((int)i), _insDir);
        _inspectBox.AddChild(_familyPick);
        var compass = new GridContainer { Columns = 3 };
        foreach (var d in new[] { Direction8.NO, Direction8.N, Direction8.NE, Direction8.O, (Direction8)(-1), Direction8.L, Direction8.SO, Direction8.S, Direction8.SE })
        {
            if ((int)d < 0) { compass.AddChild(new Control { CustomMinimumSize = new Vector2(60, 30) }); continue; }
            var dd = d;
            compass.AddChild(UiTheme.Btn(d.Code(), () => SelectInspect(_insFamily, dd), 60));
        }
        _inspectBox.AddChild(compass);
        var transport = new HBoxContainer();
        transport.AddChild(UiTheme.Btn("◀ quadro", () => StepFrame(-1)));
        _pauseBtn = UiTheme.Btn("Pausar", TogglePause, 80);
        transport.AddChild(_pauseBtn);
        transport.AddChild(UiTheme.Btn("quadro ▶", () => StepFrame(1)));
        _inspectBox.AddChild(transport);
        var speeds = new HBoxContainer();
        foreach (var s in new[] { 0.25, 0.5, 1.0 }) { var ss = s; speeds.AddChild(UiTheme.Btn($"{s}×", () => _speed = ss, 56)); }
        _inspectBox.AddChild(speeds);

        // visualização
        box.AddChild(UiTheme.Label("Visualização", 13, UiTheme.VerdeRenascimento));
        _chkGrid = Check("Grade 16/32 px (G)", on => _ground.SetGrid(on));
        _chkFeet = Check("Pés e linha do chão", on => { _fox.ShowFeet = on; _hdView.ShowFeet = on; _gameView.ShowFeet = on; });
        _chkCell = Check("Contorno do quadro", on => { _fox.ShowCell = on; _hdView.ShowCell = on; _gameView.ShowCell = on; });
        _chkHd = Check("Comparar 64 px × HD (H)", on => _hdPanel.Visible = on);
        foreach (var c in new[] { _chkGrid, _chkFeet, _chkCell, _chkHd }) box.AddChild(c);

        // matriz de estados
        box.AddChild(UiTheme.Label("Situação das 48 animações (clique para ver)", 13, UiTheme.VerdeRenascimento));
        _matrix = new StatusMatrix { Catalog = Catalog, OnPick = (f, d) => { SetMode(LabMode.Inspect); SelectInspect(f, d); } };
        box.AddChild(_matrix);
        var legend = new HBoxContainer();
        foreach (var (t, c) in new[] { ("aprovado", UiTheme.Aprovado), ("variante", UiTheme.Variante), ("espelho", UiTheme.Espelho), ("faltando", UiTheme.Faltando) })
            legend.AddChild(UiTheme.Label("■ " + t, 12, c));
        box.AddChild(legend);
        box.AddChild(UiTheme.Label($"{Catalog.TotalAvailable} de {Catalog.TotalSlots} disponíveis", 13, UiTheme.Marfim));

        _help = UiTheme.Label("WASD/setas: andar · Shift: correr · Espaço: esquiva · J: ataque leve · K: ataque pesado · 1/2/3: esquiva 0,60/0,80/0,923 s · 4–7: piloto ataque Sul · Tab: trocar modo · P: pausa · , . : quadro a quadro · Controle: analógico, A esquiva, X/Y ataques, RB correr", 12, new Color(UiTheme.Marfim, 0.7f));
        box.AddChild(_help);

        // ---- comparação 64 px × HD (canto inferior esquerdo) ----
        _hdPanel = new PanelContainer { Visible = false };
        _hdPanel.SetAnchorsPreset(Control.LayoutPreset.BottomLeft);
        _hdPanel.OffsetLeft = 12; _hdPanel.OffsetTop = -300; _hdPanel.OffsetRight = 460; _hdPanel.OffsetBottom = -12;
        root.AddChild(_hdPanel);
        var hdBox = new VBoxContainer();
        _hdPanel.AddChild(hdBox);
        _hdLabel = UiTheme.Label("64 px (×3)                HD 128 px", 13, UiTheme.Ouro);
        hdBox.AddChild(_hdLabel);
        var stage = new Control { CustomMinimumSize = new Vector2(430, 245), MouseFilter = Control.MouseFilterEnum.Ignore, ClipContents = true };
        hdBox.AddChild(stage);
        _gameView = new ClipView { Position = new Vector2(110, 230), Scale = new Vector2(3, 3) };
        _hdView = new ClipView { UseHd = true, Position = new Vector2(320, 236), Scale = new Vector2(1.6f, 1.6f) };
        stage.AddChild(_gameView);
        stage.AddChild(_hdView);
    }

    private static string FamilyName(string id) => id switch
    {
        "parado" => "Parado (DIR-002)",
        "caminhada" => "Caminhada (DIR-003)",
        "corrida" => "Corrida (DIR-004)",
        "esquiva" => "Esquiva (DIR-005)",
        "ataque_leve" => "Ataque leve (DIR-006)",
        "ataque_pesado" => "Ataque pesado (DIR-007)",
        _ => id,
    };

    private static CheckBox Check(string text, Action<bool> onToggle)
    {
        var c = new CheckBox { Text = text, FocusMode = Control.FocusModeEnum.None };
        c.Toggled += on => onToggle(on);
        return c;
    }

    /// <summary>Esquiva de teste: duração em ms (a distância e a curva não mudam).</summary>
    public void SetDodgePreset(int ms) => _dodgeDur.Value = ms;

    /// <summary>0 = V01 com o avanço atual (6 px); 1/2/3 = piloto V02 com 0/4/8 px reais. Só afeta o ataque leve Sul.</summary>
    public void SetAttackPilot(int option)
    {
        var t = Loco.Tuning;
        if (option <= 0) { t.LightAttackPilot = null; _pilotLabel.Text = $"Ativo: V01 (controle) · avanço {t.AttackLunge:0} px, igual às outras direções"; return; }
        t.LightAttackPilot = "V02";
        t.PilotLunge = option switch { 1 => 0, 2 => 4, _ => 8 };
        _pilotLabel.Text = $"Ativo: Sul V02 · avanço real {t.PilotLunge:0} px nos quadros {t.PilotLungeFromFrame}–{t.PilotLungeToFrame} · outras direções: V01/oficial com {t.AttackLunge:0} px";
    }

    public void SetTestWall(bool on) => _chkWall.ButtonPressed = on;

    private void MeasureAttack(double delta)
    {
        bool atk = Loco.State == LocomotionState.LightAttack;
        if (atk && !_wasAttacking) { _atkT = 0; _atkFrom = _fox.Position; LastAttackSource = Loco.Clip.Clip.Source; }
        if (atk) _atkT += delta;
        if (!atk && _wasAttacking)
        {
            LastAttackMs = _atkT * 1000; LastAttackPx = _fox.Position.DistanceTo(_atkFrom);
            _atkStats.Text = $"Último ataque leve: {LastAttackMs:0} ms · avançou {LastAttackPx:0.0} px";
        }
        _wasAttacking = atk;
    }

    private void MeasureDodge(double delta)
    {
        bool dodging = Loco.State == LocomotionState.Dodge;
        if (dodging && !_wasDodging) { _dodgeT = 0; _dodgeFrames = 0; _dodgeFrom = _fox.Position; }
        if (dodging) { _dodgeT += delta; _dodgeFrames++; }
        if (!dodging && _wasDodging)
        {
            LastDodgeMs = _dodgeT * 1000; LastDodgePx = _fox.Position.DistanceTo(_dodgeFrom);
            double fps = _dodgeT > 0 ? _dodgeFrames / _dodgeT : 0;
            _dodgeStats.Text = $"Última esquiva: {LastDodgeMs:0} ms · {LastDodgePx:0} px · {fps:0} FPS";
        }
        _wasDodging = dodging;
    }

    private static Control SliderRow(string name, double min, double max, double value, Action<double> set, out HSlider slider, out Label valueLabel, string unit = "px/s")
    {
        var row = new HBoxContainer();
        var l = UiTheme.Label(name, 13); l.CustomMinimumSize = new Vector2(80, 0); l.AutowrapMode = TextServer.AutowrapMode.Off;
        row.AddChild(l);
        var s = new HSlider { MinValue = min, MaxValue = max, Step = 1, Value = value, SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, FocusMode = Control.FocusModeEnum.None, CustomMinimumSize = new Vector2(150, 24) };
        var v = UiTheme.Label($"{value:0}", 13, UiTheme.Ouro); v.CustomMinimumSize = new Vector2(70, 0); v.AutowrapMode = TextServer.AutowrapMode.Off;
        s.ValueChanged += x => { set(x); v.Text = $"{x:0} {unit}"; };
        v.Text = $"{value:0} {unit}";
        row.AddChild(s); row.AddChild(v);
        slider = s; valueLabel = v;
        return row;
    }

    // ================= modos =================
    public void SetMode(LabMode m)
    {
        Mode = m;
        _playBox.Visible = m == LabMode.Play;
        _inspectBox.Visible = m == LabMode.Inspect;
        _modePlay.AddThemeColorOverride("font_color", m == LabMode.Play ? UiTheme.Ouro : UiTheme.Marfim);
        _modeInspect.AddThemeColorOverride("font_color", m == LabMode.Inspect ? UiTheme.Ouro : UiTheme.Marfim);
        if (m == LabMode.Inspect)
        {
            _fox.Position = StartPos;
            SelectInspect(_insFamily, Loco.Facing);
        }
        else Loco.ForceState(LocomotionState.Idle, _insDir);
    }

    public void SelectInspect(string family, Direction8 d)
    {
        _insFamily = family; _insDir = d; _insTimeMs = 0;
        _familyPick.Select(Catalog.Families.Keys.ToList().IndexOf(family));
        _matrix.Select(family, d);
    }

    public void SetToggles(bool grid, bool feet, bool cell, bool hd)
    {
        _chkGrid.ButtonPressed = grid; _chkFeet.ButtonPressed = feet; _chkCell.ButtonPressed = cell; _chkHd.ButtonPressed = hd;
    }

    /// <summary>Inspecionar: pausa e mostra o quadro indicado (1 = primeiro). Usado pelo teste automático.</summary>
    public void ShowFrame(int oneBased)
    {
        if (!_paused) TogglePause();
        var clip = InspectResolve().Clip;
        int f = Math.Clamp(oneBased - 1, 0, clip.FrameCount - 1);
        _insTimeMs = clip.FrameDurationsMs.Take(f).Sum() + 1;
    }

    /// <summary>Volta a tocar se estiver pausado.</summary>
    public void Resume() { if (_paused) TogglePause(); }

    private void TogglePause() { _paused = !_paused; _pauseBtn.Text = _paused ? "Tocar" : "Pausar"; }

    private void StepFrame(int delta)
    {
        if (Mode != LabMode.Inspect) return;
        if (!_paused) TogglePause();
        var clip = InspectResolve().Clip;
        int f = (clip.FrameAt(_insTimeMs, true) + delta + clip.FrameCount) % clip.FrameCount;
        _insTimeMs = clip.FrameDurationsMs.Take(f).Sum() + 1;
    }

    /// <summary>No Inspecionar o ataque leve segue o piloto escolhido (V01 ou V02).</summary>
    private ResolvedClip InspectResolve() => Catalog.Resolve(_insFamily, _insDir, _insFamily == "ataque_leve" ? Loco.Tuning.LightAttackPilot : null);

    // ================= laço =================
    public override void _Process(double delta)
    {
        if (Input.IsActionJustPressed("lab_toggle_mode")) SetMode(Mode == LabMode.Play ? LabMode.Inspect : LabMode.Play);
        if (Input.IsActionJustPressed("lab_toggle_grid")) _chkGrid.ButtonPressed = !_chkGrid.ButtonPressed;
        if (Input.IsActionJustPressed("lab_toggle_hd")) _chkHd.ButtonPressed = !_chkHd.ButtonPressed;

        ResolvedClip resolved;
        int frame;
        string stateText;
        if (Mode == LabMode.Play)
        {
            var input = SimulatedInput ?? new LocomotionInput(
                Input.GetAxis("move_left", "move_right"), Input.GetAxis("move_up", "move_down"),
                Input.IsActionPressed("run"), Input.IsActionJustPressed("dodge"),
                Input.IsActionJustPressed("attack_light"), Input.IsActionJustPressed("attack_heavy"));
            for (int k = 0; k < DodgePresetsMs.Length; k++)
                if (Input.IsActionJustPressed($"lab_dodge_preset_{k + 1}")) SetDodgePreset(DodgePresetsMs[k]);
            for (int k = 0; k < 4; k++)
                if (Input.IsActionJustPressed($"lab_attack_pilot_{k}")) SetAttackPilot(k);
            var (dx, dy) = Loco.Step(input, delta);
            var p = _fox.Position + new Vector2(dx, dy);
            p = new Vector2(Mathf.Clamp(p.X, 16, Ground.Width - 16), Mathf.Clamp(p.Y, 40, Ground.Height - 6));
            if (_wall.Visible) p = _wall.Resolve(_fox.Position, p);
            _fox.Position = p;
            MeasureDodge(delta);
            MeasureAttack(delta);
            resolved = Loco.Clip;
            frame = Loco.CurrentFrame;
            stateText = $"{StateName(Loco.State)} · {Loco.Facing.DisplayName()}";
        }
        else
        {
            if (Input.IsActionJustPressed("lab_pause")) TogglePause();
            if (Input.IsActionJustPressed("lab_prev_frame")) StepFrame(-1);
            if (Input.IsActionJustPressed("lab_next_frame")) StepFrame(1);
            if (!_paused) _insTimeMs += delta * 1000 * _speed;
            resolved = InspectResolve();
            frame = resolved.Clip.FrameAt(_insTimeMs, loop: true);
            stateText = $"{FamilyName(_insFamily)} · {_insDir.DisplayName()}";
        }

        var fam = Catalog.Families[resolved.Clip.Family];
        _fox.Show(fam, resolved.Clip, frame);
        if (_hdPanel.Visible)
        {
            // cada lado ocupa metade do painel; escala inteira para o 64 px (pixel nítido), livre para o HD
            const float boxW = 205, boxH = 225;
            float gs = Mathf.Max(1, Mathf.Floor(Mathf.Min(boxW / fam.CellWidth, boxH / fam.CellHeight)));
            float hs = Mathf.Min(boxW / fam.HdCellWidth, boxH / fam.HdCellHeight);
            _gameView.Scale = new Vector2(gs, gs);
            _gameView.Position = new Vector2(8 + (boxW - fam.CellWidth * gs) / 2 + fam.PivotX * gs, 8 + fam.PivotY * gs);
            _hdView.Scale = new Vector2(hs, hs);
            _hdView.Position = new Vector2(boxW + 18 + (boxW - fam.HdCellWidth * hs) / 2 + fam.HdPivotX * hs, 8 + fam.HdPivotY * hs);
            _hdLabel.Text = $"64 px (×{gs:0})                         HD 128 px (×{hs:0.##})";
            _gameView.Show(fam, resolved.Clip, frame);
            _hdView.Show(fam, resolved.Clip, frame);
        }
        _cam.Position = _fox.Position;

        _stateLabel.Text = stateText;
        _clipLabel.Text = $"Animação: {resolved.Clip.Family} {resolved.Clip.Direction.Code()}{(resolved.Clip.Variant != "" ? " " + resolved.Clip.Variant : "")} — {UiTheme.StateName(resolved.Clip.State)}\nOrigem: {resolved.Clip.Source}";
        _clipLabel.AddThemeColorOverride("font_color", UiTheme.StateColor(resolved.Clip.State));
        _frameLabel.Text = $"Quadro {frame + 1}/{resolved.Clip.FrameCount} · {resolved.Clip.FrameDurationsMs[frame]} ms · ciclo {resolved.Clip.TotalMs} ms"
            + (Mode == LabMode.Inspect ? $" · {_speed}×" : Loco.PlaybackRate != 1.0 ? $" · tocando em {Loco.ActionDurationMs:0} ms ({Loco.PlaybackRate:0.0}×)" : "");

        if (resolved.IsFallback)
        {
            _warn.Text = $"{FamilyLabel(resolved.Clip.Family)} {resolved.Requested.DisplayName()} ainda não existe — mostrando {resolved.Clip.Direction.DisplayName()}";
            _warn.AddThemeColorOverride("font_color", UiTheme.Faltando);
        }
        else if (resolved.Clip.State == ClipState.MirroredTemporary)
        {
            _warn.Text = $"{FamilyLabel(resolved.Clip.Family)} {resolved.Clip.Direction.DisplayName()}: espelho provisório (espada e bolsinha trocadas de lado)";
            _warn.AddThemeColorOverride("font_color", UiTheme.Espelho);
        }
        else _warn.Text = "";
    }

    private static string FamilyLabel(string id) => FamilyName(id).Split(" (")[0];

    private static string StateName(LocomotionState s) => s switch
    {
        LocomotionState.Idle => "Parado",
        LocomotionState.Walk => "Andando",
        LocomotionState.Run => "Correndo",
        LocomotionState.Dodge => "Esquivando",
        LocomotionState.LightAttack => "Ataque leve",
        LocomotionState.HeavyAttack => "Ataque pesado",
        _ => s.ToString(),
    };
}
