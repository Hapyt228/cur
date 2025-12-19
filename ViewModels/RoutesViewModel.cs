using Kursah.Core;
using Kursah.Data.Repositories; // Используется для RouteRepository
using Kursah.Models; // Используется для RouteModel
using Kursah.ViewModels; // Для AssignRouteViewModel'
using Kursah.Views; // Для AssignRouteWindow
using Microsoft.Extensions.DependencyInjection; // ⬅️ ДОБАВЬТЕ ЭТУ СТРОКУ
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows; // Используется для Application.Current.Dispatcher
using System.Windows.Input;


namespace Kursah.ViewModels
{
    public class RoutesViewModel : ViewModelBase
    {
        private readonly RouteRepository _routeRepository;
        private readonly IServiceProvider _serviceProvider;

        // Коллекция для привязки к DataGrid
        public ObservableCollection<RouteModel> Routes { get; set; } = new ObservableCollection<RouteModel>();


        // Выбранный маршрут в таблице
        private RouteModel _selectedRoute;
        public RouteModel SelectedRoute
        {
            get => _selectedRoute;
            set {
                _selectedRoute = value;
                OnPropertyChanged();

                if (EditRouteCommand is RelayCommand editCmd)
                    editCmd.RaiseCanExecuteChanged();

                if (DeleteRouteCommand is RelayCommand deleteCmd)
                    deleteCmd.RaiseCanExecuteChanged();

            }
        }

        // Команды CRUD
        public ICommand LoadRoutesCommand { get; set; }
        public ICommand AddRouteCommand { get; set; }
        public ICommand EditRouteCommand { get; set; }
        public ICommand DeleteRouteCommand { get; set; }

        // Обновите конструктор для инициализации команд
        public RoutesViewModel(RouteRepository routeRepository, IServiceProvider serviceProvider)
        {
            _routeRepository = routeRepository;
            _serviceProvider = serviceProvider;


            LoadRoutesCommand = new RelayCommand(async o => await LoadRoutesAsync());

            // Инициализация команд CRUD
            AddRouteCommand = new RelayCommand(async o => await AddRouteAsync());
            EditRouteCommand = new RelayCommand(async o => await EditRouteAsync(),
                                                o => SelectedRoute != null && SelectedRoute.Id > 0);
            DeleteRouteCommand = new RelayCommand(async o => await DeleteRouteAsync(),
                                                  o => SelectedRoute != null && SelectedRoute.Id > 0);
            // ... остальные команды ...
        }

        private async Task LoadRoutesAsync()
        {
            var routes = await _routeRepository.GetAllAsync();

            Application.Current.Dispatcher.Invoke(() =>
            {
                Routes.Clear();
                foreach (var route in routes.OrderBy(r => r.Id))
                {
                    Routes.Add(route);
                }
                SelectedRoute = null;
            });
        }
        private async Task AddRouteAsync()
        {
            var addEditVM = new AddRouteViewModel();

            var window = new AddRouteWindow
            {
                DataContext = addEditVM
            };

            bool? result = window.ShowDialog();

            if (result == true)
            {
                var newRoute = addEditVM.Route;

                // 🚨 КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: Устраняем конфликт отслеживания ID=0
                var conflictingRoute = Routes.FirstOrDefault(r => r.Id == -1);

                if (conflictingRoute != null)
                {
                    // Отсоединяем старый объект с Id=0 от контекста
                    _routeRepository.Detach(conflictingRoute);
                }

                // 3. Добавление в базу данных
                // newRoute.Id = 0, но EF Core теперь не видит конфликта и 
                // присвоит ему новый, уникальный Id после сохранения.
                await _routeRepository.AddAsync(newRoute);

                // 4. Сохранение изменений в БД (здесь newRoute получает реальный Id)
                await _routeRepository.SaveChangesAsync();

                // 5. Обновление UI-коллекции
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // Объект newRoute теперь содержит Id, присвоенный базой данных
                    Routes.Add(newRoute);
                    SelectedRoute = newRoute;
                    MessageBox.Show($"Маршрут '{newRoute.RouteName}' успешно добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                });
            }
        }

        // Внутри RoutesViewModel.cs

        private async Task EditRouteAsync()
        {
            if (SelectedRoute == null || SelectedRoute.Id <= 0) // Используем Id <= 0, чтобы исключить Id = -1
            {
                MessageBox.Show("Пожалуйста, выберите корректный маршрут для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Создаем копию объекта для передачи в форму (Идеальный MVVM: клонирование)
            var routeToEdit = SelectedRoute;
            var addEditVM = new AddRouteViewModel(routeToEdit);

            var window = new AddRouteWindow { DataContext = addEditVM };
            bool? result = window.ShowDialog();

            if (result == true)
            {
                // 1. Отсоединяем объект от контекста, чтобы его можно было обновить
                _routeRepository.Detach(routeToEdit);

                // 2. Обновляем в базе данных: явно помечаем как Modified и сохраняем
                _routeRepository.Update(routeToEdit); // Update в репозитории должен быть

                await _routeRepository.SaveChangesAsync();

                MessageBox.Show($"Маршрут '{routeToEdit.RouteName}' успешно обновлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // 3. После сохранения данных, нам нужно обновить отображение в коллекции,
                // так как изменения могли произойти через клонированную сущность.
                // Хотя мы работали с оригинальным SelectedRoute, это иногда помогает обновить UI
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // Просто заставляем DataGrid обновиться
                    var index = Routes.IndexOf(routeToEdit);
                    if (index >= 0)
                    {
                        // Удаляем и вставляем объект, чтобы заставить DataGrid перерисовать строку
                        Routes.RemoveAt(index);
                        Routes.Insert(index, routeToEdit);
                        SelectedRoute = routeToEdit;
                    }
                });
            }
            else
            {
                // Если была отмена, мы должны повторно загрузить маршрут из БД, 
                // чтобы откатить все изменения, сделанные в полях ввода XAML до нажатия "Отмена"
                await LoadRoutesAsync(); // Перезагрузка всей коллекции - простой, но эффективный откат
            }
        }

        // Внутри RoutesViewModel.cs

        private async Task DeleteRouteAsync()
        {
            // Блокируем удаление зарезервированного маршрута
            if (SelectedRoute == null || SelectedRoute.Id <= 0) // Исключаем Id = -1 и Id = 0
            {
                MessageBox.Show("Нельзя удалить зарезервированный маршрут.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить маршрут {SelectedRoute.RouteName}?",
                                         "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var routeToDelete = SelectedRoute;

                // 1. Отсоединяем от контекста, если он там есть, чтобы избежать ошибок отслеживания
                _routeRepository.Detach(routeToDelete);

                // 2. Удаление из БД (просто Remove, SaveChangesAsync)
                _routeRepository.Remove(routeToDelete);
                await _routeRepository.SaveChangesAsync();

                // 3. Удаление из коллекции в UI-потоке
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Routes.Remove(routeToDelete);
                    // 🚨 КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ 3: Сбрасываем выбор
                    SelectedRoute = null;
                });
            }
        }


        private void ExecuteEditRoute(object parameter)
        {
            if (SelectedRoute == null || SelectedRoute.Id <= 0) return;

            // 1. Создаем глубокую копию для редактирования (защита от "Отмены")
            var originalRoute = SelectedRoute;
            var tempRoute = new RouteModel
            {
                Id = originalRoute.Id,
                RouteName = originalRoute.RouteName,
                Description = originalRoute.Description
            };

            // 2. Создаем и показываем окно с копией
            var viewModel = new AddRouteViewModel(tempRoute);
            var window = new Views.AddRouteWindow { DataContext = viewModel };

            var dialogResult = window.ShowDialog();

            if (dialogResult == true && viewModel.DialogResult == true)
            {
                // 3. Пользователь нажал "Сохранить", применяем изменения к оригинальному объекту
                originalRoute.RouteName = tempRoute.RouteName;
                originalRoute.Description = tempRoute.Description;

                // 4. Сохраняем в БД в фоновом режиме
                Task.Run(async () =>
                {
                    try
                    {
                        _routeRepository.Update(originalRoute);
                        await _routeRepository.SaveChangesAsync();

                        MessageBox.Show($"Маршрут '{originalRoute.RouteName}' успешно обновлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении маршрута: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        await LoadRoutesAsync(); // Перезагрузить данные
                    }
                });
            }
        }
    }
}