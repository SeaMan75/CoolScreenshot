using System.Collections.ObjectModel;
using CoolScreenshot.Core.Models.Shapes;

namespace CoolScreenshot.Core.Models;

public class Layer
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; set; } = "Слой";
    public bool IsVisible { get; set; } = true;
    public bool IsLocked { get; set; }
    public float Opacity { get; set; } = 1f;

    // Используем ObservableCollection, чтобы UI (WPF) сам обновлялся при изменении
    public ObservableCollection<ShapeBase> Shapes { get; } = new();
}