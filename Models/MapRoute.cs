using System.Collections.Generic;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Media;

namespace Kursah.Models
{
    public class MapRoute
    {
        public int RouteId { get; set; }        // <‑‑ добавили
        public string Name { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#FF0000";
        public List<Point> Points { get; set; } = new();
        public List<int> MainStops { get; set; } = new();

        public SolidColorBrush Color =>
            (SolidColorBrush)new BrushConverter().ConvertFromString(ColorHex);
    }

}
