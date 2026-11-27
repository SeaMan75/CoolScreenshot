namespace CoolScreenshot.Core.Models.Shapes;

public abstract class ShapeBase
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; } = "Shape";
    public bool IsVisible { get; set; } = true;
    public bool IsSelected { get; set; }
    public StrokeStyle Style { get; set; } = new();

    // Границы шейпа (нужно для выделения мышкой)
    public abstract Rect2D GetBoundingBox();
}