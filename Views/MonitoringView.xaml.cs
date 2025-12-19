using Kursah.Models;
using Kursah.ViewModels;
using System.Collections.Specialized;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Kursah.Views
{
    public partial class MonitoringView : UserControl
    {
        public MonitoringView()
        {
            InitializeComponent();
            Loaded += MonitoringView_Loaded;
            DataContextChanged += MonitoringView_DataContextChanged;
        }

        private void MonitoringView_Loaded(object sender, RoutedEventArgs e)
        {
            RedrawMap();
        }

        private void MonitoringView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is MonitoringViewModel oldVm)
            {
                oldVm.Trams.CollectionChanged -= Trams_CollectionChanged;
                oldVm.PropertyChanged -= Vm_PropertyChanged;
            }

            if (e.NewValue is MonitoringViewModel vm)
            {
                vm.Trams.CollectionChanged += Trams_CollectionChanged;
                vm.PropertyChanged += Vm_PropertyChanged;
            }

            RedrawMap();
        }

        private void Trams_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            RedrawMap();
        }

        private void Vm_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(MonitoringViewModel.MapRoutes))
                RedrawMap();
        }

        private void RedrawMap()
        {
            if (MapCanvas == null) return;
            MapCanvas.Children.Clear();

            if (DataContext is not MonitoringViewModel vm) return;

            // ВРЕМЕННАЯ ОТЛАДКА
            System.Diagnostics.Debug.WriteLine($"Trams count: {vm.Trams.Count}");

            foreach (var route in vm.MapRoutes)
                DrawRoute(route);

            foreach (var tram in vm.Trams)
            {
                System.Diagnostics.Debug.WriteLine($"Tram {tram.TramNumber}, RouteId={tram.RouteId}");
                DrawTramOnRoute(vm, tram);
            }
        }


        private void DrawRoute(MapRoute route)
        {
            var brush = route.Color;

            var line = new Polyline
            {
                Stroke = brush,
                StrokeThickness = 5,
                StrokeLineJoin = PenLineJoin.Round,
                StrokeEndLineCap = PenLineCap.Round,
                StrokeStartLineCap = PenLineCap.Round,
                Opacity = 0.95
            };


            foreach (var p in route.Points)
                line.Points.Add(p);

            MapCanvas.Children.Add(line);

            for (int i = 0; i < route.Points.Count; i++)
            {
                var p = route.Points[i];
                bool isMain = route.MainStops.Contains(i);
                double r = isMain ? 10 : 6;
                DrawStop(p.X, p.Y, r, brush);
            }
        }

        private void DrawStop(double x, double y, double radius, Brush color)
        {
            var ellipse = new Ellipse
            {
                Width = radius * 2,
                Height = radius * 2,
                Fill = Brushes.White,
                Stroke = color,
                StrokeThickness = radius >= 9 ? 3 : 2
            };

            Canvas.SetLeft(ellipse, x - radius);
            Canvas.SetTop(ellipse, y - radius);
            MapCanvas.Children.Add(ellipse);
        }


        private void DrawTramOnRoute(MonitoringViewModel vm, Tram tram)
        {
            System.Diagnostics.Debug.WriteLine(
                $"DrawTramOnRoute: TramId={tram.Id}, TramNumber={tram.TramNumber}, RouteId={tram.RouteId}");

            if (tram.RouteId == null)
                return;

            var mapRoute = vm.MapRoutes.FirstOrDefault(r => r.RouteId == tram.RouteId.Value);
            System.Diagnostics.Debug.WriteLine(
                mapRoute == null
                    ? "  MapRoute NOT FOUND"
                    : $"  MapRoute FOUND: RouteId={mapRoute.RouteId}, Points={mapRoute.Points.Count}");

            if (mapRoute == null || mapRoute.Points.Count == 0)
                return;

            var brush = mapRoute.Color;
            int midIndex = mapRoute.Points.Count / 2;
            var p = mapRoute.Points[midIndex];

            var rawName = tram.Route?.RouteName ?? string.Empty;
            var label = new string(rawName.Where(char.IsDigit).ToArray());
            System.Diagnostics.Debug.WriteLine($"  Label='{label}', point=({p.X},{p.Y})");

            DrawTramArrow(p.X, p.Y, brush, label);
        }


        private void DrawTramArrow(double x, double y, Brush color, string label)
        {
            System.Diagnostics.Debug.WriteLine($"DrawTramArrow at ({x},{y}) label='{label}'");

            var triangle = new Polygon
            {
                Fill = color,
                Stroke = Brushes.White,
                StrokeThickness = 1.5,
                Points = new PointCollection
    {
        new Point(x, y - 9),
        new Point(x - 7, y + 7),
        new Point(x + 7, y + 7)
    }
            };

            var badge = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(8),
                BorderBrush = Brushes.Black,
                BorderThickness = new Thickness(0.5),
                Padding = new Thickness(4, 0, 4, 0),
            };
            var text = new TextBlock
            {
                Text = label,
                Foreground = Brushes.Black,
                FontWeight = FontWeights.Bold,
                FontSize = 14
            };
            badge.Child = text;

            Canvas.SetLeft(badge, x + 10);
            Canvas.SetTop(badge, y - 8);
            MapCanvas.Children.Add(badge);
            MapCanvas.Children.Add(triangle);

        }
        private string ExtractDigits(string source) =>
        new string(source.Where(char.IsDigit).ToArray());


    }
}
