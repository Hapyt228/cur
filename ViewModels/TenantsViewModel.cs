using Kursah.Core;
using Kursah.Data.Repositories; // Используется для TenantRepository
using Kursah.Models; // Используется для Tenant
using Kursah.Views;
using Microsoft.EntityFrameworkCore; // Для миграций, если нужно
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Курсач.Services;

namespace Kursah.ViewModels
{
    public class TenantsViewModel : ViewModelBase
    {
        private readonly TenantRepository _tenantRepository;

        private readonly WorkHoursService _workHoursService;

        public ICommand RecalculateHoursCommand { get; set; }

        // Коллекция для привязки к DataGrid
        public ObservableCollection<Tenant> Tenants { get; set; } = new ObservableCollection<Tenant>();


        // Выбранный машиниста в таблице
        private Tenant _selectedTenant;
        public Tenant SelectedTenant
        {
            get => _selectedTenant;
            set
            {
                _selectedTenant = value;
                OnPropertyChanged();
                if (EditTenantCommand is RelayCommand editCmd) editCmd.RaiseCanExecuteChanged();
                if (DeleteTenantCommand is RelayCommand deleteCmd) deleteCmd.RaiseCanExecuteChanged();
            }
        }

        // Команды CRUD
        public ICommand LoadTenantsCommand { get; set; }
        public ICommand AddTenantCommand { get; set; }
        public ICommand EditTenantCommand { get; set; }
        public ICommand DeleteTenantCommand { get; set; }

        public ICommand AddHoursCommand { get; set; }


        public TenantsViewModel(TenantRepository tenantRepository, WorkHoursService workHoursService)
        {
            _tenantRepository = tenantRepository;
            _workHoursService = workHoursService;


            // Инициализация команд
            LoadTenantsCommand = new RelayCommand(async o => await LoadTenantsAsync());
            AddTenantCommand = new RelayCommand(async o => await AddTenantAsync());
            // Кнопки активны, если что-то выбрано и Id > 0

            EditTenantCommand = new RelayCommand(async o => await EditTenantAsync(),
                                                 o => SelectedTenant != null && SelectedTenant.Id > 0);
            DeleteTenantCommand = new RelayCommand(async o => await DeleteTenantAsync(),
                                                   o => SelectedTenant != null && SelectedTenant.Id > 0);

            AddHoursCommand = new RelayCommand(async o => await AddHoursAsync(),
    o => SelectedTenant != null && SelectedTenant.Id > 0);

            RecalculateHoursCommand = new RelayCommand(async o => await RecalculateHoursAsync());


        }

        // Логика загрузки данных
        private async Task LoadTenantsAsync()
        {
            // Используем await, чтобы дождаться данных
            var tenants = await _tenantRepository.GetAllAsync();

            // Очищаем коллекцию перед загрузкой новых данных
            Application.Current.Dispatcher.Invoke(() =>
            {
                Tenants.Clear();
                foreach (var tenant in tenants.OrderBy(t => t.Id))
                {
                    Tenants.Add(tenant);
                }
                SelectedTenant = null;
            });
        }

        private async Task RecalculateHoursAsync()
        {
            var now = DateTime.Now;
            await _workHoursService.RecalculateMonthlyHoursAsync(now.Year, now.Month);
            await LoadTenantsAsync();
            MessageBox.Show("Часы работы за текущий месяц пересчитаны.",
                "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }





        // --- ЛОГИКА ДОБАВЛЕНИЯ ---
        private async Task AddTenantAsync()
        {
            // 1. Создаем ViewModel для модального окна (новый машиниста)
            var addEditVM = new AddEditTenantViewModel();

            // 2. Создаем и показываем окно
            var window = new AddEditTenantWindow
            {
                DataContext = addEditVM // Устанавливаем DataContext
            };

            bool? result = window.ShowDialog();

            if (result == true)
            {
                // Пользователь нажал "Сохранить"
                var newTenant = addEditVM.Tenant;

                // 3. Добавление в базу данных
                await _tenantRepository.AddAsync(newTenant);
                await _tenantRepository.SaveChangesAsync();

                // 4. Обновление UI-коллекции
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Tenants.Add(newTenant);
                    SelectedTenant = newTenant;
                    MessageBox.Show($"Машинист '{newTenant.TenantName}' успешно добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                });
            }
        }

        // --- ЛОГИКА РЕДАКТИРОВАНИЯ ---
        private async Task EditTenantAsync()
        {
            if (SelectedTenant == null || SelectedTenant.Id <= 0)
            {
                MessageBox.Show("Пожалуйста, выберите машиниста для редактирования.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Внимание: Передаем существующий объект (SelectedTenant). 
            // Изменения в окне будут сразу отражаться в SelectedTenant.
            var tenantToEdit = SelectedTenant;
            var addEditVM = new AddEditTenantViewModel(tenantToEdit);

            var window = new AddEditTenantWindow { DataContext = addEditVM };
            bool? result = window.ShowDialog();

            if (result == true)
            {
                // Пользователь нажал "Сохранить"

                // Отсоединяем объект от контекста, чтобы его можно было обновить
                _tenantRepository.Detach(tenantToEdit);

                // 4. Обновление в базе данных
                _tenantRepository.Update(tenantToEdit);
                await _tenantRepository.SaveChangesAsync();

                MessageBox.Show($"Машинист '{tenantToEdit.TenantName}' успешно обновлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // После сохранения данных, обновим UI
                Application.Current.Dispatcher.Invoke(() =>
                {
                    // Обновляем DataGrid, чтобы UI отразил изменения (например, сортировку)
                    var index = Tenants.IndexOf(tenantToEdit);
                    if (index >= 0)
                    {
                        Tenants.RemoveAt(index);
                        Tenants.Insert(index, tenantToEdit);
                        SelectedTenant = tenantToEdit;
                    }
                });
            }
            else
            {
                // ⚠️ ВАЖНО: Если пользователь нажал "Отмена", нужно откатить изменения!
                // Простейший способ — перезагрузить все данные
                await LoadTenantsAsync();
            }
        }

        // --- ЛОГИКА УДАЛЕНИЯ ---
        private async Task DeleteTenantAsync()
        {
            if (SelectedTenant == null || SelectedTenant.Id <= 0)
            {
                MessageBox.Show("Пожалуйста, выберите машиниста для удаления.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Вы уверены, что хотите удалить машиниста {SelectedTenant.TenantName}?",
                                              "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var tenantToDelete = SelectedTenant;

                // Удаление из БД
                _tenantRepository.Remove(tenantToDelete);
                await _tenantRepository.SaveChangesAsync();

                // Удаление из коллекции в UI-потоке
                Application.Current.Dispatcher.Invoke(() =>
                {
                    Tenants.Remove(tenantToDelete);
                    SelectedTenant = null; // Сбрасываем выбор
                });

                MessageBox.Show($"Машинист '{tenantToDelete.TenantName}' успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private async Task AddHoursAsync()
        {
            if (SelectedTenant == null || SelectedTenant.Id <= 0)
                return;

            // Здесь для простоты добавим фиксированное количество часов, например 8.
            // Позже можно заменить на ввод из окна (TextBox) или отдельный диалог.
            double hoursToAdd = 8;

            SelectedTenant.MonthlyWorkHours += hoursToAdd;

            _tenantRepository.Update(SelectedTenant);
            await _tenantRepository.SaveChangesAsync();

            MessageBox.Show(
                $"Машинисту '{SelectedTenant.TenantName}' добавлено {hoursToAdd} часов. " +
                $"Итого за месяц: {SelectedTenant.MonthlyWorkHours}.",
                "Часы обновлены",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

    }
}