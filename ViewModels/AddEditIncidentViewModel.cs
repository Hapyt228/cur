using Kursah.Core;
using Kursah.Models;
using Kursah.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows;
using System.Threading.Tasks;
using System.Linq;

namespace Kursah.ViewModels
{
    public class AddEditIncidentViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;

        // ✅ ИСПРАВЛЕНО: Свойство должно быть доступно для записи (set)
        private Incident _incident;
        public Incident Incident
        {
            get => _incident;
            set
            {
                _incident = value;
                OnPropertyChanged();
                UpdateWindowTitle();
                Task.Run(ExecuteLoadTrams);
            }
        }

        private string _windowTitle = "Добавить/Редактировать инцидент";
        public string WindowTitle
        {
            get => _windowTitle;
            private set { _windowTitle = value; OnPropertyChanged(); }
        }

        public bool? DialogResult { get; private set; }

        public ObservableCollection<Tram> AllTrams { get; set; } = new ObservableCollection<Tram>();
        public ObservableCollection<string> AllCriticalities { get; set; } = new ObservableCollection<string>
        {

              "ДТП (Collision)",
              "Поломка (Breakdown)",
              "Задержка (Delay)",
              "Вандализм (Vandalism)",
              "Прочее"
        };

        private Tram _selectedTram;
        public Tram SelectedTram
        {
            get => _selectedTram;
            set
            {
                _selectedTram = value;
                OnPropertyChanged();
                // Обновляем TramId и TramNumber в Incident
                if (Incident != null)
                {
                    Incident.TramId = value?.Id;
                    Incident.TramNumber = value?.TramNumber ?? 0;
                }
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditIncidentViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
            CancelCommand = new RelayCommand(ExecuteCancel);
        }

        private void UpdateWindowTitle()
        {
            if (Incident != null)
            {
                WindowTitle = Incident.Id > 0 ? $"Редактирование инцидента №{Incident.Id}" : "Регистрация нового инцидента";
            }
        }

        private async Task ExecuteLoadTrams()
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var tramRepository = scope.ServiceProvider.GetRequiredService<TramRepository>();
                var trams = await tramRepository.GetAllIncludingAsync(t => t.Tenant);

                Application.Current.Dispatcher.Invoke(() =>
                {
                    AllTrams.Clear();
                    foreach (var tram in trams.OrderBy(t => t.TramNumber))
                    {
                        AllTrams.Add(tram);
                    }

                    // Установка текущего выбранного трамвая
                    if (Incident != null && Incident.Id > 0 && Incident.TramId > 0)
                    {
                        SelectedTram = AllTrams.FirstOrDefault(t => t.Id == Incident.TramId);
                    }
                    // Если это новый инцидент, выбираем первый трамвай по умолчанию
                    else if (Incident != null && Incident.Id == 0 && AllTrams.Any())
                    {
                        SelectedTram = AllTrams.First();
                    }

                });
            }
        }

        private bool CanExecuteSave(object parameter)
        {
            // Валидация: инцидент должен быть, трамвай должен быть выбран, и описание не должно быть пустым
            return Incident != null &&
                   SelectedTram != null &&
                   Incident.TramId.HasValue &&
                   !string.IsNullOrWhiteSpace(Incident.Description) &&
                   !string.IsNullOrWhiteSpace(Incident.Criticality);
        }

        private void ExecuteSave(object parameter)
        {
            if (Incident.IncidentDate == null)
            {
                MessageBox.Show("Укажите дату и время инцидента.");
                return;
            }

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

