using System.Collections.ObjectModel;

namespace CoolScreenshot.Core.Models;

public class Document
{
    public string FilePath { get; set; } = string.Empty;
    public bool IsModified { get; set; }

    // Слои. Нулевой слой — это всегда сам скриншот (фон).
    public ObservableCollection<Layer> Layers { get; } = new();
}