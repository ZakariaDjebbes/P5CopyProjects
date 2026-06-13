using Core.Drawing;
using SFML.Graphics;
using ZGeometry.Primitives.Line;
using ZGeometry.Primitives.Point;

namespace Raycast2D;

public class Ray(Vector2D<float> position, Vector2D<float> direction)
{
    public const float MaxDistance = 10_000f;
    private readonly Color _color = Color.Yellow;

    public Vector2D<float> Position  { get; set; } = position;
    public Vector2D<float> Direction { get; set; } = direction.Normalize();
    public float Length = MaxDistance;

    public Line<float> Line { get; set; } = new(position, position + direction.Normalize() * MaxDistance);

    public void DrawSelf()
    {
        Line = new Line<float>(Position, Position + Direction * Length);
        Line.DrawSelf(_color); 
    }
}