namespace CoolScreenshot.Core.Models.Shapes;

public class ArrowShape : ShapeBase
{
    public Point2D Start { get; set; }
    public Point2D End { get; set; }
    public Point2D ControlPoint { get; set; } // Для изгиба

    public ArrowShape()
    {
        Name = "Стрелка";
    }

    public override Rect2D GetBoundingBox()
    {
        float minX = MathF.Min(Start.X, MathF.Min(End.X, ControlPoint.X));
        float minY = MathF.Min(Start.Y, MathF.Min(End.Y, ControlPoint.Y));
        float maxX = MathF.Max(Start.X, MathF.Max(End.X, ControlPoint.X));
        float maxY = MathF.Max(Start.Y, MathF.Max(End.Y, ControlPoint.Y));

        // Добавляем отступ на толщину линии
        float padding = Style.Thickness + 5f;
        return new Rect2D(minX - padding, minY - padding, maxX - minX + padding * 2, maxY - minY + padding * 2);
    }
}