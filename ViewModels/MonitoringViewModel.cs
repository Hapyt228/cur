using System;
using System.Collections.ObjectModel;
using System.Windows.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Linq;
using Kursah.Models;
using Kursah.Core;
using Kursah.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore; // ✅ ДОБАВЬТЕ ЭТОТ USING

namespace Kursah.ViewModels
{
    public class MonitoringViewModel : ViewModelBase
    {
        private readonly TramRepository _tramRepository;

        public ObservableCollection<Tram> Trams { get; } = new();
        public ObservableCollection<MapRoute> MapRoutes { get; } = new();



        public MonitoringViewModel(TramRepository tramRepository)
        {
            _tramRepository = tramRepository;

            InitializeMapRoutes();
            _ = LoadTramsAsync();
        }

        private void InitializeMapRoutes()
        {
            MapRoutes.Clear();

            // 1: диагональ слева‑снизу вправо‑верх
            MapRoutes.Add(new MapRoute
            {
                RouteId = 17,
                Name = "Маршрут 1",
                ColorHex = "#FFE53935",
                Points = new List<Point>
        {
            new Point(60, 440),
            new Point(180, 360),
            new Point(320, 300),
            new Point(520, 220),
            new Point(740, 80)
        },
                MainStops = new List<int> { 0, 4 }
            });

            // 2: дуга снизу‑слева к центру
            MapRoutes.Add(new MapRoute
            {
                RouteId = 18,
                Name = "Маршрут 2",
                ColorHex = "#FF1E88E5",
                Points = new List<Point>
        {
            new Point(80, 300),
            new Point(200, 340),
            new Point(340, 360),
            new Point(520, 340),
            new Point(720, 320)
        },
                MainStops = new List<int> { 0, 4 }
            });

            // 3: почти вертикально слева
            MapRoutes.Add(new MapRoute
            {
                RouteId = 19,
                Name = "Маршрут 3",
                ColorHex = "#FF43A047",
                Points = new List<Point>
        {
            new Point(140, 80),
            new Point(160, 180),
            new Point(170, 260),
            new Point(180, 340),
            new Point(190, 440)
        },
                MainStops = new List<int> { 0, 4 }
            });

            // 4: дуга сверху‑слева к правому краю
            MapRoutes.Add(new MapRoute
            {
                RouteId = 20,
                Name = "Маршрут 4",
                ColorHex = "#FFFDD835",
                Points = new List<Point>
        {
            new Point(80, 120),
            new Point(220, 140),
            new Point(380, 160),
            new Point(560, 190),
            new Point(760, 210)
        },
                MainStops = new List<int> { 0, 4 }
            });

            // 5: слева‑снизу в центр
            MapRoutes.Add(new MapRoute
            {
                RouteId = 21,
                Name = "Маршрут 5",
                ColorHex = "#FF8E24AA",
                Points = new List<Point>
        {
            new Point(60, 460),
            new Point(200, 420),
            new Point(360, 360),
            new Point(480, 280),
            new Point(580, 200)
        },
                MainStops = new List<int> { 0, 4 }
            });

            // 6: справа‑снизу вверх
            MapRoutes.Add(new MapRoute
            {
                RouteId = 22,
                Name = "Маршрут 6",
                ColorHex = "#FF00897B",
                Points = new List<Point>
        {
            new Point(760, 440),
            new Point(640, 360),
            new Point(560, 280),
            new Point(520, 200),
            new Point(500, 80)
        },
                MainStops = new List<int> { 0, 4 }
            });
        }


        private async Task LoadTramsAsync()
        {
            var trams = await _tramRepository.GetQueryable()
                .Include(t => t.Route)
                .AsNoTracking()
                .ToListAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                Trams.Clear();
                foreach (var t in trams)
                    Trams.Add(t);
            });
        }

      
        public async Task ReloadTramsAsync() => await LoadTramsAsync();

    }
}