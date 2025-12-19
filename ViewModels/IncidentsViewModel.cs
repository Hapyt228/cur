using Kursah.Core;
using Kursah.Data.Repositories;
using Kursah.Models;
using Kursah.Views;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace Kursah.ViewModels
{
    public class IncidentsViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;

        public ObservableCollection<Incident> Incidents { get; set; } = new ObservableCollection<Incident>();

        private Incident _selectedIncident;
        public Incident SelectedIncident
        {
            get => _selectedIncident;
            set
            {
                _selectedIncident = value;
                OnPropertyChanged();
                (EditIncidentCommand as RelayCommand)?.RaiseCanExecuteChanged();
                (DeleteIncidentCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand LoadIncidentsCommand { get; set; }
        public ICommand AddIncidentCommand { get; set; }
        public ICommand EditIncidentCommand { get; set; }
        public ICommand DeleteIncidentCommand { get; set; }

        public IncidentsViewModel(IncidentRepository incidentRepository, IServiceProvider serviceProvider)
        {
            // IncidentRepository (первый аргумент) игнорируем, используем только IServiceProvider
            _serviceProvider = serviceProvider;

            LoadIncidentsCommand = new RelayCommand(async o => await LoadIncidentsAsync());
            AddIncidentCommand = new RelayCommand(o => ExecuteAddIncident());
            EditIncidentCommand = new RelayCommand(o => ExecuteEditIncident(), o => SelectedIncident != null);
            DeleteIncidentCommand = new RelayCommand(async o => await ExecuteDeleteIncident(), o => SelectedIncident != null);
            Task.Run(LoadIncidentsAsync);
        }

        private async Task LoadIncidentsAsync()
        {
            using (var dbScope = _serviceProvider.CreateScope())
            {
                var incidentRepository = dbScope.ServiceProvider.GetRequiredService<IncidentRepository>();
                var incidents = await incidentRepository.GetAllWithTramAndDriverAsync();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    Incidents.Clear();
                    foreach (var incident in incidents.OrderByDescending(i => i.IncidentDate))
                    {
                        Incidents.Add(incident);
                    }
                });
            }
        }

        private void ExecuteAddIncident()
        {
            using (var vmScope = _serviceProvider.CreateScope())
            {
                var newIncident = new Incident();

                // ❗ Явно создаем AddEditIncidentViewModel, передавая Incident
                // и используя serviceProvider из текущего vmScope.
                var viewModel = vmScope.ServiceProvider.GetRequiredService<AddEditIncidentViewModel>();

                viewModel.Incident = newIncident;

                var window = new AddEditIncidentWindow { DataContext = viewModel };

                if (window.ShowDialog() == true && viewModel.DialogResult == true)
                {
                    Task.Run(async () =>
                    {
                        using (var dbScope = _serviceProvider.CreateScope())
                        {
                            try
                            {
                                var freshRepository = dbScope.ServiceProvider.GetRequiredService<IncidentRepository>();

                                // ❗ Убедимся, что TramId установлен, а Tram = null перед сохранением
                                // TramId уже должен быть установлен в SelectedTram.set в AddEditIncidentViewModel
                                newIncident.Tram = null; // Очищаем навигационное свойство

                                await freshRepository.AddAsync(newIncident);
                                await freshRepository.SaveChangesAsync();

                                await LoadIncidentsAsync();
                                MessageBox.Show($"Инцидент успешно добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка при добавлении инцидента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            }
                        }
                    });
                }
            }
        }

        private void ExecuteEditIncident()
        {
            if (SelectedIncident == null) return;

            var originalIncident = SelectedIncident;
            var tempIncident = (Incident)originalIncident.Clone();

            // ✅ ИСПРАВЛЕНО: Явное создание ViewModel, используя IServiceProvider для разрешения зависимостей
            using (var vmScope = _serviceProvider.CreateScope())
            {
                // ❗ Явно создаем AddEditIncidentViewModel, передавая Incident
                // и используя serviceProvider из текущего vmScope.
                var viewModel = vmScope.ServiceProvider.GetRequiredService<AddEditIncidentViewModel>();
                viewModel.Incident = tempIncident;

                var window = new AddEditIncidentWindow { DataContext = viewModel };

                if (window.ShowDialog() == true && viewModel.DialogResult == true)
                {
                    Task.Run(async () =>
                    {
                        using (var dbScope = _serviceProvider.CreateScope())
                        {
                            try
                            {
                                // 1. Обновление оригинального объекта данными из клона
                                Application.Current.Dispatcher.Invoke(() =>
                                {
                                    originalIncident.IncidentDate = tempIncident.IncidentDate;
                                    originalIncident.TramId = tempIncident.TramId;
                                    originalIncident.Description = tempIncident.Description;
                                    originalIncident.Criticality = tempIncident.Criticality;
                                    // ❗ Не устанавливаем Tram, так как это не нужно для сохранения,
                                    // а может привести к ошибке. Просто обновим TramId.
                                    originalIncident.Tram = viewModel.SelectedTram;
                                    OnPropertyChanged(nameof(SelectedIncident));
                                });

                                // 2. Сохранение изменений в БД
                                var freshRepository = dbScope.ServiceProvider.GetRequiredService<IncidentRepository>();

                                await freshRepository.UpdateAsync(originalIncident);
                                await freshRepository.SaveChangesAsync();

                                MessageBox.Show($"Инцидент успешно обновлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show($"Ошибка при обновлении инцидента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                await LoadIncidentsAsync();
                            }
                        }
                    });
                }
            }
        }

        private async Task ExecuteDeleteIncident()
        {
            if (SelectedIncident == null) return;

            var result = MessageBox.Show($"Вы уверены, что хотите удалить инцидент от {SelectedIncident.IncidentDate.ToShortDateString()}?",
                                         "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                using (var dbScope = _serviceProvider.CreateScope())
                {
                    var freshRepository = dbScope.ServiceProvider.GetRequiredService<IncidentRepository>();
                    var incidentToRemove = SelectedIncident;

                    try
                    {
                        // ❗ Проблема: Remove в BaseRepository, вероятно, не является асинхронным.
                        // Если Remove() не возвращает Task, его нужно вызывать без await.
                        // Если он асинхронный (await freshRepository.RemoveAsync(incidentToRemove)), то все ОК.
                        // Если в BaseRepository нет RemoveAsync, используйте Add/Update/Remove из DbSet<T>

                        // Исправляю на синхронный Remove, как было в предыдущей версии:
                        freshRepository.Remove(incidentToRemove);
                        await freshRepository.SaveChangesAsync();

                        Application.Current.Dispatcher.Invoke(() =>
                        {
                            Incidents.Remove(incidentToRemove);
                            SelectedIncident = null;
                        });

                        MessageBox.Show($"Инцидент успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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