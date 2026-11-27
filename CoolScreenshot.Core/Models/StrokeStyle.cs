namespace CoolScreenshot.Core.Models;

public class StrokeStyle
{
    public float Red { get; set; } = 1f;
    public float Green { get; set; } = 1f;
    public float Blue { get; set; } = 1f;
    public float Alpha { get; set; } = 1f;
    public float Thickness { get; set; } = 3f;
    public bool HasShadow { get; set; }
    public float ShadowBlur { get; set; } = 5f;
}