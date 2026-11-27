namespace CoolScreenshot.Core.Models;

// readonly struct — потому что точки в математике неизменяемы. 
// Это ускоряет работу и защищает от случайных багов.
public readonly record struct Point2D(float X, float Y)
{
    public static Point2D Zero => new(0, 0);

    public float DistanceTo(Point2D other)
    {
        float dx = X - other.X;
        float dy = Y - other.Y;
        return MathF.Sqrt(dx * dx + dy * dy);
    }

    public static Point2D operator +(Point2D a, Point2D b) => new(a.X + b.X, a.Y + b.Y);
    public static Point2D operator -(Point2D a, Point2D b) => new(a.X - b.X, a.Y - b.Y);
}

public readonly record struct Rect2D(float X, float Y, float Width, float Height)
{
    public bool Contains(Point2D point) =>
        point.X >= X && point.X <= X + Width &&
        point.Y >= Y && point.Y <= Y + Height;
}