using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Kursah.Core;
using Kursah.Models;
using Kursah.Data.Repositories;
using System.Windows;
using System.Linq;

namespace Kursah.ViewModels
{
    public class AddEditTramViewModel : ViewModelBase
    {
        private readonly RouteRepository _routeRepository;
        private readonly TenantRepository _tenantRepository;

        // --- Свойства для привязки ---
        public Tram Tram { get; }
        public string WindowTitle { get; }
        public bool? DialogResult { get; private set; }

        public ObservableCollection<RouteModel> AllRoutes { get; set; } = new ObservableCollection<RouteModel>();
        public ObservableCollection<Tenant> AllTenants { get; set; } = new ObservableCollection<Tenant>();

        private RouteModel _selectedRoute;
        public RouteModel SelectedRoute
        {
            get => _selectedRoute;
            set
            {
                _selectedRoute = value;
                OnPropertyChanged();
                // ✅ Обновляем Foreign Key ID при выборе из ComboBox
                if (value != null) Tram.RouteId = value.Id;
                // Активация команды (если нужно)
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        private Tenant _selectedTenant;
        public Tenant SelectedTenant
        {
            get => _selectedTenant;
            set
            {
                _selectedTenant = value;
                OnPropertyChanged();
                // ✅ Обновляем Foreign Key ID при выборе из ComboBox
                if (value != null) Tram.TenantId = value.Id;
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // --- Конструктор и загрузка ---
        public AddEditTramViewModel(Tram tram, RouteRepository routeRepository, TenantRepository tenantRepository)
        {
            _routeRepository = routeRepository;
            _tenantRepository = tenantRepository;

            // Если tram == null, это добавление, иначе - редактирование
            Tram = tram ?? new Tram();
            WindowTitle = tram == null ? "Добавить новый трамвай" : $"Редактировать трамвай {Tram.Id}: {Tram.ModelName}";

            SaveCommand = new RelayCommand(o => ExecuteSave(o), o => CanExecuteSave());
            CancelCommand = new RelayCommand(o => ExecuteCancel(o));

            // Запускаем асинхронную загрузку списков
            Task.Run(LoadLookupDataAsync);
        }

        private async Task LoadLookupDataAsync()
        {
            // 1. Загрузка Маршрутов
            var routes = await _routeRepository.GetAllAsync();
            Application.Current.Dispatcher.Invoke(() =>
            {
                AllRoutes.Clear();
                // ⚠️ КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Используем Id = -1 для "Без маршрута", как в сидинге
                AllRoutes.Add(new RouteModel { Id = -1, RouteName = "— Без маршрута —", Description = "Резерв" });
                foreach (var r in routes.OrderBy(r => r.Id)) AllRoutes.Add(r);

                // Выбираем текущий маршрут трамвая
                SelectedRoute = AllRoutes.FirstOrDefault(r => r.Id == Tram.RouteId);
            });

            // 2. Загрузка Машинистаов (Предполагаем, что у Tenant тоже есть запись с Id = -1)
            var tenants = await _tenantRepository.GetAllAsync();
            Application.Current.Dispatcher.Invoke(() =>
            {
                AllTenants.Clear();
                // ⚠️ КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Используем Id = -1 для "Без машинистаа"
                AllTenants.Add(new Tenant { Id = -1, TenantName = "— Без машиниста —" });
                foreach (var t in tenants.OrderBy(t => t.Id)) AllTenants.Add(t);

                // Выбираем текущего машинистаа трамвая
                SelectedTenant = AllTenants.FirstOrDefault(t => t.Id == Tram.TenantId);
            });
        }

        // --- Логика сохранения ---

        private bool CanExecuteSave()
        {
            if (Tram == null)
                return false;

            // Модель не пуста и не состоит из пробелов
            if (string.IsNullOrWhiteSpace(Tram.ModelName))
                return false;

            // Инв. номер – только положительное число
            if (Tram.TramNumber <= 0)
                return false;

            // Вместимость – тоже положительное число
            if (Tram.Capacity <= 0)
                return false;

            // Маршрут и арендатор выбраны
            if (SelectedRoute == null || SelectedTenant == null)
                return false;

            return true;
        }


        private void ExecuteSave(object parameter)
        {
            if (SelectedTenant == null || SelectedTenant.Id <= 0)
            {
                Tram.TenantId = null;
            }
            else
            {
                Tram.TenantId = SelectedTenant.Id;
            }

            // 2. Установка RouteId
            if (SelectedRoute == null || SelectedRoute.Id == -1) // -1 для "Без маршрута"
            {
                Tram.RouteId = null;
            }
            else
            {
                Tram.RouteId = SelectedRoute.Id;
            }

            Tram.Route = null;
            Tram.Tenant = null;

            DialogResult = true;
            CloseWindow(parameter as Window);
        }

        private void ExecuteCancel(object parameter)
        {
            DialogResult = false;
            CloseWindow(parameter as Window);
        }

        private void CloseWindow(Window window)
        {
            if (window != null)
            {
                window.DialogResult = DialogResult;
                window.Close();
            }
        }
    }
}