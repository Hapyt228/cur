using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using Kursah.Core;
using Kursah.Data.Repositories;
using Kursah.Models;
using System.Linq;
using System.Windows;
using Microsoft.EntityFrameworkCore; // Для Eager Loading
using Microsoft.Extensions.DependencyInjection; 
using System; // <-- НУЖЕН
using Kursah.Views;
using Microsoft.Extensions.Hosting; // ⬅️ ДОБАВЬТЕ ЭТУ СТРОКУ (если еще нет)



namespace Kursah.ViewModels
{
    public class TramsViewModel : ViewModelBase
    {
        private readonly TramRepository _tramRepository;
        private readonly IServiceProvider _serviceProvider;


        public ObservableCollection<Tram> Trams { get; set; } = new ObservableCollection<Tram>();

        private Tram _selectedTram;
        public Tram SelectedTram
        {
            get => _selectedTram;
            set
            {
                _selectedTram = value;
                OnPropertyChanged();
                // Активация команд
                if (EditTramCommand is RelayCommand editCmd) editCmd.RaiseCanExecuteChanged();
                if (DeleteTramCommand is RelayCommand deleteCmd) deleteCmd.RaiseCanExecuteChanged();
            }
        }

        public ICommand LoadTramsCommand { get; set; }
        public ICommand AddTramCommand { get; set; }
        public ICommand EditTramCommand { get; set; }
        public ICommand DeleteTramCommand { get; set; }

        public TramsViewModel(TramRepository tramRepository, IServiceProvider serviceProvider)
        {
            _tramRepository = tramRepository;
            _serviceProvider = serviceProvider; 

            // Инициализация команд
            LoadTramsCommand = new RelayCommand(async o => await LoadTramsAsync());
            AddTramCommand = new RelayCommand(async o => await AddTramAsync()); // Больше не заглушка
            EditTramCommand = new RelayCommand(async o => await EditTramAsync(),
                                                o => SelectedTram != null && SelectedTram.Id > 0); // Больше не заглушка
            DeleteTramCommand = new RelayCommand(async o => await DeleteTramAsync(),
                                                 o => SelectedTram != null && SelectedTram.Id > 0);

            Task.Run(LoadTramsAsync);
        }

        private async Task LoadTramsAsync()
        {
            // Здесь нужен специальный метод репозитория с Include() для загрузки Route и Tenant
            var trams = await _tramRepository.GetAllIncludingAsync(t => t.Route, t => t.Tenant);

            Application.Current.Dispatcher.Invoke(() =>
            {
                Trams.Clear();
                foreach (var tram in trams.OrderBy(t => t.TramNumber))
                {
                    Trams.Add(tram);
                }
                SelectedTram = null;
            });
        }
        private async Task AddTramAsync()
        {
            var newTram = new Tram();

            using (var scope = _serviceProvider.CreateScope())
            {
                // Создаем VM, получая репозитории из DI-контейнера
                var addEditVM = new AddEditTramViewModel(
                    newTram,
                    scope.ServiceProvider.GetRequiredService<RouteRepository>(),
                    scope.ServiceProvider.GetRequiredService<TenantRepository>()
                );

                var window = new AddEditTramWindow { DataContext = addEditVM };

                if (window.ShowDialog() == true)
                {
                    // Проверка уникальности машиниста
                    if (newTram.TenantId.HasValue && newTram.TenantId > 0)
                    {
                        using (var innerScope = _serviceProvider.CreateScope())
                        {
                            var tramRepo = innerScope.ServiceProvider.GetRequiredService<TramRepository>();

                            var existingTram = (await tramRepo.GetAllAsync())
                                .FirstOrDefault(t => t.TenantId == newTram.TenantId);

                            if (existingTram != null)
                            {
                                MessageBox.Show(
                                    $"Выбранный машинист уже закреплён за трамваем №{existingTram.TramNumber}. " +
                                    "Один машинист может обслуживать только один трамвай.",
                                    "Ошибка назначения машиниста",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);

                                return;
                            }
                        }
                    }

                    await _tramRepository.AddAsync(newTram);
                    await _tramRepository.SaveChangesAsync();
                    await LoadTramsAsync();
                    MessageBox.Show(
                $"Трамвай '{newTram.ModelName}' (№{newTram.TramNumber}) успешно добавлен.",
                "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    if (Application.Current.MainWindow?.DataContext is MainViewModel mainVm)
                    {
                        await mainVm.MonitoringVM.ReloadTramsAsync();
                    }

                }

            }

        }

        private async Task EditTramAsync()
        {
            if (SelectedTram == null || SelectedTram.Id <= 0) return;

            // 1. Создаем глубокую копию для редактирования (защита от "Отмены")
            var originalTram = SelectedTram;
            var tempTram = new Tram
            {
                Id = originalTram.Id,
                ModelName = originalTram.ModelName,
                TramNumber = originalTram.TramNumber,
                Capacity = originalTram.Capacity,
                RouteId = originalTram.RouteId,
                TenantId = originalTram.TenantId,
                // X, Y, Speed не копируем, так как они управляются MonitoringViewModel
            };

            // 2. Создаем изолированный Scope для получения репозиториев
            using (var scope = _serviceProvider.CreateScope())
            {
                var routeRepository = scope.ServiceProvider.GetRequiredService<RouteRepository>();
                var tenantRepository = scope.ServiceProvider.GetRequiredService<TenantRepository>();

                // 3. Создаем ViewModel для окна редактирования
                var viewModel = new AddEditTramViewModel(tempTram, routeRepository, tenantRepository);
                var window = new Views.AddEditTramWindow { DataContext = viewModel };

                var dialogResult = window.ShowDialog();

                if (dialogResult == true && viewModel.DialogResult == true)
                {
                    originalTram.ModelName = tempTram.ModelName;
                    originalTram.TramNumber = tempTram.TramNumber;
                    originalTram.Capacity = tempTram.Capacity;
                    originalTram.RouteId = tempTram.RouteId;
                    originalTram.TenantId = tempTram.TenantId;
                    originalTram.Route = viewModel.SelectedRoute;
                    originalTram.Tenant = viewModel.SelectedTenant;

                    // 1. Проверка: один машинист – один трамвай
                    if (originalTram.TenantId.HasValue && originalTram.TenantId > 0)
                    {
                        using (var checkScope = _serviceProvider.CreateScope())
                        {
                            var tramRepo = checkScope.ServiceProvider.GetRequiredService<TramRepository>();

                            var trams = await tramRepo.GetAllAsync();
                            var existingTram = trams.FirstOrDefault(t =>
                                t.TenantId == originalTram.TenantId &&
                                t.Id != originalTram.Id);

                            if (existingTram != null)
                            {
                                MessageBox.Show(
                                    $"Выбранный машинист уже закреплён за трамваем №{existingTram.TramNumber}. " +
                                    "Один машинист может обслуживать только один трамвай.",
                                    "Ошибка назначения машиниста",
                                    MessageBoxButton.OK,
                                    MessageBoxImage.Error);

                                await LoadTramsAsync();
                                return;
                            }
                        }
                    }


                    try
                    {
                        _tramRepository.Update(originalTram);
                        await _tramRepository.SaveChangesAsync();
                        originalTram.NotifyPropertyChange(nameof(Tram.CurrentRouteName));
                        originalTram.NotifyPropertyChange(nameof(Tram.CurrentTenantName));
                        MessageBox.Show(
                            $"Трамвай №{originalTram.TramNumber} успешно обновлен.",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при обновлении трамвая: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        await LoadTramsAsync(); // Перезагружаем данные
                    }
                }
            }
        }

        private async Task DeleteTramAsync()
        {
            if (SelectedTram == null || SelectedTram.Id <= 0)
            {
                MessageBox.Show("Пожалуйста, выберите трамвай для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить трамвай №{SelectedTram.TramNumber} ({SelectedTram.ModelName})?",
                                         "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                // 🚨 КРИТИЧЕСКОЕ ИСПРАВЛЕНИЕ: 
                // Создаем минимальную копию трамвая с заполненным ТОЛЬКО ID.
                // Это предотвращает проверку параллелизма по полям X, Y, Speed.
                var minimalTramToDelete = new Tram { Id = SelectedTram.Id };

                // Сохраняем ссылку на объект из UI, чтобы потом удалить его из коллекции
                var uiTramReference = SelectedTram;

                // Создаем изолированный Scope для операции удаления
                using (var scope = _serviceProvider.CreateScope())
                {
                    var freshRepository = scope.ServiceProvider.GetRequiredService<TramRepository>();

                    try
                    {
                        // 1. Удаление с использованием свежего контекста и минимальной модели.
                        // EF Core увидит, что это новый объект с ID, 
                        // и сгенерирует DELETE, проверяющий только ID.
                        freshRepository.Remove(minimalTramToDelete);
                        await freshRepository.SaveChangesAsync();

                        // 2. Удаление из коллекции в UI-потоке
                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Trams.Remove(uiTramReference);
                            SelectedTram = null;
                        });

                        MessageBox.Show($"Трамвай успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    catch (Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException)
                    {
                        // Дополнительная обработка на случай, если его удалил кто-то другой
                        MessageBox.Show("Ошибка: Трамвай был удален или изменен другим процессом. Обновите список.",
                                        "Ошибка параллелизма", MessageBoxButton.OK, MessageBoxImage.Error);
                        await LoadTramsAsync(); // Перезагружаем данные
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Произошла ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}