using Core.Drawing;
using Core.Drawing.DrawOption;
using Core.Drawing.UserInterface;
using Core.Engine;
using SFML.Graphics;
using SFML.System;
using ZGeometry.Primitives.Line;
using ZGeometry.Primitives.Point;

namespace MathFuncViewer;

public class MathFuncViewer() : UserWindow(860, 680, "Math Function Viewer !")
{
    private CartesianPlane cartesianPlane;
    private Func<float, float> displayedFunction = x => (x * x + (float)Math.Exp(x) / x) / (float)Math.Log(x * x) + 3;

    private float planeSizeX, planeSizeY;
    private float viewScale = 20.0f;
    private float checkStep = 0.1f;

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
        planeSizeX = Width / 2;
        planeSizeY = Height / 2;
        cartesianPlane = new CartesianPlane(new Vector2D<float>(Width / 2, Height / 2), planeSizeX, planeSizeY);
        BuildUi();
        _canvas.OnStart();
    }

    private void BuildUi()
    {
        var panel = new UiStackPanel { Spacing = 8, Alignment = ItemAlignment.Start };

        panel.Add(new UiText { Content = "View controls", CharacterSize = 22, Color = UiTheme.Accent });

        // viewScale
        panel.Add(new UiText
        {
            CharacterSize = 15,
            ContentProvider = () => $"View scale: {viewScale:0.000}"
        });
        var viewScaleSlider = panel.Add(new UiSlider { Min = 1f, Max = 100f, Size = new Vector2f(220, 22) });
        viewScaleSlider.ValueChanged += v => { viewScale = v; cartesianPlane.MarkDirty(); };;
        viewScaleSlider.SetValue(viewScale);

        // checkStep
        panel.Add(new UiText
        {
            CharacterSize = 15,
            ContentProvider = () => $"Checking steps: {checkStep:0.0000}"
        });
        var checkStepSlider = panel.Add(new UiSlider { Min = 0.0001f, Max = 1.0f, Size = new Vector2f(220, 22) });
        checkStepSlider.ValueChanged += v => { checkStep = v; cartesianPlane.MarkDirty(); };
        checkStepSlider.SetValue(checkStep);

        _controls.SetContent(panel);
        _canvas.Add(_controls);
    }

    protected override void Update() => _canvas.OnUpdate();

    protected override void Render()
    {
        GameContext.CurrentWindow.Clear(Color.White);
        cartesianPlane.SetFunction(displayedFunction, viewScale, checkStep); // only rebuilds when dirty
        cartesianPlane.Draw();
        _canvas.OnRender();
    }
}

internal class CartesianPlane(Vector2D<float> origin, float sizeX, float sizeY)
{
    public Vector2D<float> Origin { get; set; } = origin;

    private readonly Line<float> xPLanePos = Line<float>.Create((origin.X, origin.Y), (origin.X + sizeX, origin.Y));
    private readonly Line<float> yPLanePos = Line<float>.Create((origin.X, origin.Y), (origin.X, origin.Y - sizeY));
    private readonly Line<float> xPLaneNeg = Line<float>.Create((origin.X, origin.Y), (origin.X - sizeX, origin.Y));
    private readonly Line<float> yPLaneNeg = Line<float>.Create((origin.X, origin.Y), (origin.X, origin.Y + sizeY));

    private VertexArray _curve = new(PrimitiveType.LineStrip);
    private VertexArray _ticks = new(PrimitiveType.Lines);
    private bool _dirty = true;
    private Func<float, float> _func;
    private float _viewScale;
    private float _checkStep;

    public void SetFunction(Func<float, float> func, float viewScale, float checkStep)
    {
        if (func == _func && _viewScale == viewScale && _checkStep == checkStep) return;
        _func = func;
        _viewScale = viewScale;
        _checkStep = checkStep;
        _dirty = true;
    }

    public void MarkDirty() => _dirty = true;

    private void Rebuild()
    {
        // curve
        _curve.Clear();
        for (var x = -sizeX; x < sizeX; x += _checkStep)
        {
            var px = Origin.X + x;
            var py = Origin.Y - _func(x / _viewScale) * _viewScale;
            if (float.IsFinite(py))
                _curve.Append(new Vertex(new Vector2f(px, py), Color.Green));
        }

        // ticks
        _ticks.Clear();
        const float tickHalf = 5f;

        var xCount = (int)(sizeX / _viewScale);
        for (var i = -xCount; i <= xCount; i++)
        {
            if (i == 0) continue;
            var x = Origin.X + i * _viewScale;
            _ticks.Append(new Vertex(new Vector2f(x, Origin.Y - tickHalf), Color.Black));
            _ticks.Append(new Vertex(new Vector2f(x, Origin.Y + tickHalf), Color.Black));
        }

        var yCount = (int)(sizeY / _viewScale);
        for (var i = -yCount; i <= yCount; i++)
        {
            if (i == 0) continue;
            var y = Origin.Y + i * _viewScale;
            _ticks.Append(new Vertex(new Vector2f(Origin.X - tickHalf, y), Color.Black));
            _ticks.Append(new Vertex(new Vector2f(Origin.X + tickHalf, y), Color.Black));
        }

        _dirty = false;
    }

    public void Draw()
    {
        if (_dirty) Rebuild();

        var axisOptions = new DrawOptions { FillColor = Color.Black };
        xPLanePos.DrawSelf(axisOptions);
        xPLaneNeg.DrawSelf(axisOptions);
        yPLanePos.DrawSelf(axisOptions);
        yPLaneNeg.DrawSelf(axisOptions);

        GameContext.CurrentWindow.Draw(_ticks);
        GameContext.CurrentWindow.Draw(_curve);
    }
}