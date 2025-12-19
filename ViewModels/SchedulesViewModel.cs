using Kursah.Core;
using Kursah.Data.Repositories;
using Kursah.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Kursah.ViewModels
{
    public class SchedulesViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly TramScheduleRepository _scheduleRepository;
        private readonly TramRepository _tramRepository;
        private readonly RouteRepository _routeRepository;

        public ObservableCollection<TramSchedule> Schedules { get; set; } = new();
        public ObservableCollection<Tram> AllTrams { get; set; } = new();
        public ObservableCollection<RouteModel> AllRoutes { get; set; } = new();

        private TramSchedule _selectedSchedule;
        public TramSchedule SelectedSchedule
        {
            get => _selectedSchedule;
            set
            {
                _selectedSchedule = value;
                OnPropertyChanged();
                (EditScheduleCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteScheduleCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand LoadSchedulesCommand { get; }
        public ICommand AddScheduleCommand { get; }
        public ICommand EditScheduleCommand { get; }
        public ICommand DeleteScheduleCommand { get; }

        public SchedulesViewModel(IServiceProvider serviceProvider,
                          TramScheduleRepository scheduleRepository,
                          TramRepository tramRepository,
                          RouteRepository routeRepository)
        {
            _serviceProvider = serviceProvider;
            _scheduleRepository = scheduleRepository;
            _tramRepository = tramRepository;
            _routeRepository = routeRepository;

            LoadSchedulesCommand = new RelayCommand(async o => await LoadSchedulesAsync());
            AddScheduleCommand = new RelayCommand(async o => await AddScheduleAsync());
            EditScheduleCommand = new RelayCommand(async o => await EditScheduleAsync(),
                                                     o => SelectedSchedule != null && SelectedSchedule.Id > 0);
            DeleteScheduleCommand = new RelayCommand(async o => await DeleteScheduleAsync(),
                                                     o => SelectedSchedule != null && SelectedSchedule.Id > 0);

            _ = LoadDictionariesAsync();
            _ = LoadSchedulesAsync();
        }


        private async Task LoadDictionariesAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var tramRepo = scope.ServiceProvider.GetRequiredService<TramRepository>();
            var routeRepo = scope.ServiceProvider.GetRequiredService<RouteRepository>();

            var trams = await tramRepo.GetAllIncludingAsync(t => t.Route);
            var routes = await routeRepo.GetAllAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                AllTrams.Clear();
                foreach (var t in trams.OrderBy(t => t.TramNumber))
                    AllTrams.Add(t);

                AllRoutes.Clear();
                foreach (var r in routes.OrderBy(r => r.RouteName))
                    AllRoutes.Add(r);
            });
        }


        private async Task LoadSchedulesAsync()
        {
            var schedules = await _scheduleRepository.GetAllIncludingAsync(
                s => s.Tram,
                s => s.Route);

            Application.Current.Dispatcher.Invoke(() =>
            {
                Schedules.Clear();
                foreach (var s in schedules.OrderBy(s => s.RouteId).ThenBy(s => s.StartTime))
                    Schedules.Add(s);
            });
        }

        private async Task AddScheduleAsync()
        {
            // перед открытием окна обновляем маршруты и трамваи
            await LoadDictionariesAsync();

            var schedule = new TramSchedule
            {
                StartTime = DateTime.Today.AddHours(6),
                EndTime = DateTime.Today.AddHours(10)
            };

            var vm = new AddEditScheduleViewModel(schedule, AllTrams, AllRoutes);
            var window = new Views.AddEditScheduleWindow { DataContext = vm };

            if (window.ShowDialog() == true)
            {
                await _scheduleRepository.AddAsync(schedule);
                await _scheduleRepository.SaveChangesAsync();
                await LoadSchedulesAsync();
            }
        }

        private async Task EditScheduleAsync()
        {
            if (SelectedSchedule == null || SelectedSchedule.Id <= 0)
                return;

            await LoadDictionariesAsync(); // тоже обновляем словари

            var copy = new TramSchedule
            {
                Id = SelectedSchedule.Id,
                TramId = SelectedSchedule.TramId,
                RouteId = SelectedSchedule.RouteId,
                StartTime = SelectedSchedule.StartTime,
                EndTime = SelectedSchedule.EndTime
            };

            var vm = new AddEditScheduleViewModel(copy, AllTrams, AllRoutes);
            var window = new Views.AddEditScheduleWindow { DataContext = vm };

            if (window.ShowDialog() == true)
            {
                SelectedSchedule.TramId = copy.TramId;
                SelectedSchedule.RouteId = copy.RouteId;
                SelectedSchedule.StartTime = copy.StartTime;
                SelectedSchedule.EndTime = copy.EndTime;

                _scheduleRepository.Update(SelectedSchedule);
                await _scheduleRepository.SaveChangesAsync();
                await LoadSchedulesAsync();
            }
        }


        private async Task DeleteScheduleAsync()
        {
            if (SelectedSchedule == null || SelectedSchedule.Id <= 0)
                return;

            var result = MessageBox.Show(
                "Удалить выбранную смену расписания?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                _scheduleRepository.Remove(SelectedSchedule);
                await _scheduleRepository.SaveChangesAsync();
                await LoadSchedulesAsync();
            }
        }
    }
}
