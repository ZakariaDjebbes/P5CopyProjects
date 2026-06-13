using Core.Drawing;
using Core.Engine;
using SFML.Graphics;
using SFML.Window;
using ZGeometry.Logic;
using ZGeometry.Primitives.Line;
using ZGeometry.Primitives.Point;

namespace Raycast2D;

public class Raycast2D() : UserWindow(1480, 960, "Raycast2D")
{
    private const int BoundariesCount = 5;
    private const float RaysAngleStep = 0.5f;
    private readonly Color _boundariesColor = Color.White;

    private readonly List<Line<float>> _boundaries = [];
    private readonly List<Ray> _rays = [];

    protected override void Start()
    {
        var rnd = new Random();

        for (var i = 0; i < BoundariesCount; i++)
        {
            var x1 = rnd.NextSingle() * Width;
            var y1 = rnd.NextSingle() * Height;
            var x2 = rnd.NextSingle() * Width;
            var y2 = rnd.NextSingle() * Height;

            _boundaries.Add(Line<float>.Create((x1, y1), (x2, y2)));
        }

        for (var angle = 0.0f; angle < 360; angle += RaysAngleStep)
        {
            var radians = angle * MathF.PI / 180f;

            _rays.Add(new Ray((0, 0), (MathF.Cos(radians), MathF.Sin(radians))
            ));
        }
    }

    protected override void Update()
    {
        var mousePos = Mouse.GetPosition(GameContext.CurrentWindow);

        foreach (var ray in _rays)
        {
            ray.Position = (mousePos.X, mousePos.Y);
            ray.Length = Ray.MaxDistance;
            ray.Line = new Line<float>(ray.Position, ray.Position + ray.Direction * Ray.MaxDistance);

            Vector2D<float>? rayIntersection = null;
            foreach (var boundary in _boundaries)
            {
                var intersections = ray.Line.Intersects(boundary).ToList();
                if (intersections.Count == 0) continue;

                var intersection = intersections[0];
                if (rayIntersection is null || (intersection - ray.Position).Magnitude() < (rayIntersection.Value - ray.Position).Magnitude())
                    rayIntersection = intersection;
            }

            if (rayIntersection is not null)
                ray.Length = (rayIntersection.Value - ray.Position).Magnitude();
        }
    }

    protected override void Render()
    {
        Draw.Clear();
        _rays.ForEach(r => r.DrawSelf());
        _boundaries.ForEach(b => b.DrawSelf(_boundariesColor));
    }
}