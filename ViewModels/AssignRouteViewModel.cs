using Kursah.Core;
using Kursah.Models;
using Kursah.Data.Repositories;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using System.Threading.Tasks;
using System.Linq;

namespace Kursah.ViewModels
{
    public class AssignRouteViewModel : ViewModelBase
    {
        private readonly TramRepository _tramRepository;
        private readonly RouteRepository _routeRepository;

        // Коллекции для ComboBox'ов
        public ObservableCollection<Tram> Trams { get; set; } = new ObservableCollection<Tram>();
        // Добавляем опцию "Нет маршрута" (RouteId = 0)
        public ObservableCollection<RouteModel> Routes { get; set; } = new ObservableCollection<RouteModel>();

        private Tram _selectedTram;
        public Tram SelectedTram
        {
            get => _selectedTram;
            set { _selectedTram = value; OnPropertyChanged(); }
        }

        private RouteModel _selectedRoute;
        public RouteModel SelectedRoute
        {
            get => _selectedRoute;
            set { _selectedRoute = value; OnPropertyChanged(); }
        }

        public ICommand AssignCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public bool IsAssigned { get; private set; } = false;

        // ✅ Получаем оба репозитория через DI
        public AssignRouteViewModel(TramRepository tramRepository, RouteRepository routeRepository)
        {
            _tramRepository = tramRepository;
            _routeRepository = routeRepository;

            AssignCommand = new RelayCommand(async o => await ExecuteAssignCommand(o), o => CanExecuteAssignCommand());
            CancelCommand = new RelayCommand(o => ExecuteCancelCommand(o));

            Task.Run(LoadDataAsync);
        }

        private async Task LoadDataAsync()
        {
            // Загрузка трамваев
            var trams = await _tramRepository.GetAllAsync();
            foreach (var tram in trams)
            {
                App.Current.Dispatcher.Invoke(() => Trams.Add(tram));
            }

            // Загрузка маршрутов, добавляем опцию "Без маршрута"
            Routes.Add(new RouteModel { Id = -1, RouteName = "— Без маршрута —", Description = "Отменен" });
            var routes = await _routeRepository.GetAllAsync();
            foreach (var route in routes.OrderBy(r => r.Id))
            {
                App.Current.Dispatcher.Invoke(() => Routes.Add(route));
            }

            // Выбираем первый элемент по умолчанию
            SelectedTram = Trams.FirstOrDefault();
            SelectedRoute = Routes.FirstOrDefault(r => r.Id == -1);
        }

        private bool CanExecuteAssignCommand()
        {
            // Команда доступна, если выбран трамвай и маршрут
            return SelectedTram != null && SelectedRoute != null;
        }

        private async Task ExecuteAssignCommand(object parameter)
        {
            // Обновляем маршрут трамвая в базе данных
            await _tramRepository.UpdateRouteAsync(SelectedTram.Id, SelectedRoute.Id);

            IsAssigned = true;

            // Закрываем окно (parameter - это Window, который нужно закрыть)
            (parameter as System.Windows.Window)?.Close();
        }

        private void ExecuteCancelCommand(object parameter)
        {
            IsAssigned = false;
            (parameter as System.Windows.Window)?.Close();
        }
    }
}