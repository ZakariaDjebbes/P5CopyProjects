using Core.Drawing.DrawOption;
using Core.Drawing.UserInterface;
using Core.Engine;
using Core.Utils;
using SFML.Graphics;
using SFML.System;
using SFML.Window;

namespace WaterDropSimulation;

public class WaterDropSimulation() : UserWindow(640, 480, "Water drop simulation")
{
    private const int CellSize = 1;

    private readonly Color _deepBlue = new(50, 107, 168);
    private int _rows;
    private int _columns;

    private float[,] _prev; // height buffer (previous step)
    private float[,] _curr; // height buffer (current step)

    private byte[] _pixels;
    private Texture _texture;
    private Sprite _sprite;

    // --- tweakable parameters (driven by the UI) ---
    private float _damping = 0.99f;
    private float _dropStrength = 500f;
    private int _brushRadius = 1;
    private bool _paused;

    // --- UI ---
    private readonly UiCanvas _canvas = new();
    private readonly UiCard _controls = new()
    {
        Anchor = Anchor.TopRight,
        Margin = new Vector2f(-12, 12),
        Padding = new Vector2f(14, 12),
        GradientEndColor = UiTheme.SurfaceVariant
    };


    protected override void Start()
    {
        _rows = (int)Width / CellSize; // horizontal cell count (x)
        _columns = (int)Height / CellSize; // vertical cell count (y)

        _prev = new float[_rows, _columns];
        _curr = new float[_rows, _columns];

        _pixels = new byte[_rows * _columns * 4];
        _texture = new Texture((uint)_rows, (uint)_columns);
        _sprite = new Sprite(_texture);

        AddDrop(_rows / 2, _columns / 2);
        BuildUi();
        _canvas.OnStart();
    }

    private void BuildUi()
    {
        var panel = new UiStackPanel { Spacing = 8, Alignment = ItemAlignment.Start };

        panel.Add(new UiText { Content = "Water controls", CharacterSize = 22, Color = UiTheme.Accent });

        // Damping
        panel.Add(new UiText
        {
            CharacterSize = 15,
            ContentProvider = () => $"Damping: {_damping:0.000}"
        });
        var damping = panel.Add(new UiSlider { Min = 0.90f, Max = 0.999f, Size = new Vector2f(220, 22) });
        damping.ValueChanged += v => _damping = v;
        damping.SetValue(_damping);

        // Drop strength
        panel.Add(new UiText
        {
            CharacterSize = 15,
            ContentProvider = () => $"Drop strength: {_dropStrength:0}"
        });
        var strength = panel.Add(new UiSlider { Min = 100f, Max = 1500f, Size = new Vector2f(220, 22) });
        strength.ValueChanged += v => _dropStrength = v;
        strength.SetValue(_dropStrength);

        // Brush radius
        panel.Add(new UiText
        {
            CharacterSize = 15,
            ContentProvider = () => $"Brush radius: {_brushRadius}"
        });
        var brush = panel.Add(new UiSlider { Min = 0f, Max = 8f, Size = new Vector2f(220, 22) });
        brush.ValueChanged += v => _brushRadius = (int)MathF.Round(v);
        brush.SetValue(_brushRadius);

        // Pause
        var pause = panel.Add(new UiCheckbox { Label = "Paused", Checked = _paused });
        pause.CheckedChanged += c => _paused = c;

        // Clear
        var clear = panel.Add(new UiButton { Size = new Vector2f(220, 40), Label = "Clear" });
        clear.Clicked += Clear;

        // FPS readout
        panel.Add(new UiText
        {
            CharacterSize = 14,
            Color = UiTheme.AccentDark,
            ContentProvider = () => $"FPS: {GameContext.Fps:0}"
        });

        _controls.SetContent(panel);
        _canvas.Add(_controls);
    }

    protected override void FixedUpdate()
    {
        if (_paused) return;

        for (var i = 1; i < _rows - 1; i++)
        for (var j = 1; j < _columns - 1; j++)
        {
            _curr[i, j] = (_prev[i - 1, j] + _prev[i + 1, j] +
                           _prev[i, j - 1] + _prev[i, j + 1]) / 2f - _curr[i, j];
            _curr[i, j] *= _damping;
        }

        (_prev, _curr) = (_curr, _prev);
    }

    protected override void Update()
    {
        _canvas.OnUpdate(); // lay out + hit-test widgets first

        PaintFromMouse();
        FillPixels();
        _texture.Update(_pixels);
    }

    protected override void Render()
    {
        GameContext.CurrentWindow.Clear(Color.White);
        GameContext.CurrentWindow.Draw(_sprite);
        _canvas.OnRender(); // UI on top
    }

    private void PaintFromMouse()
    {
        if (!Mouse.IsButtonPressed(Mouse.Button.Left)) return;

        var mouse = MouseUtils.GetUiMousePosition();

        // Don't drop water while interacting with the control panel.
        if (_controls is not null && _controls.Bounds.Contains(mouse.X, mouse.Y)) return;

        var ci = (int)(mouse.X / CellSize);
        var cj = (int)(mouse.Y / CellSize);

        for (var di = -_brushRadius; di <= _brushRadius; di++)
        for (var dj = -_brushRadius; dj <= _brushRadius; dj++)
            if (di * di + dj * dj <= _brushRadius * _brushRadius)
                AddDrop(ci + di, cj + dj);
    }

    private void FillPixels()
    {
        for (var i = 0; i < _rows; i++)
        for (var j = 0; j < _columns; j++)
        {
            var idx = (j * _rows + i) * 4;
            _pixels[idx + 0] = _deepBlue.R;
            _pixels[idx + 1] = _deepBlue.G;
            _pixels[idx + 2] = _deepBlue.B;
            _pixels[idx + 3] = (byte)Math.Clamp(_prev[i, j], 0, 255);
        }
    }

    private void AddDrop(int i, int j)
    {
        if (i > 0 && i < _rows - 1 && j > 0 && j < _columns - 1)
            _prev[i, j] = _dropStrength;
    }

    private void Clear()
    {
        Array.Clear(_prev);
        Array.Clear(_curr);
    }
}