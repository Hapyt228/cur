using Kursah.Core;
using Kursah.Models;
using Kursah.Data.Repositories;
using System.Windows.Input;
using System.Windows;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Kursah.ViewModels
{
    public class AddIncidentViewModel : ViewModelBase
    {
        private readonly IncidentRepository _incidentRepository;
        private readonly TramRepository _tramRepository;

        public string WindowTitle { get; } = "Регистрация нового инцидента";
        public bool? DialogResult { get; private set; }

        public Incident NewIncident { get; } // Объект для привязки полей


        // Коллекция для ComboBox трамваев (для TramNumber)
        public ObservableCollection<Tram> AllTrams { get; set; } = new ObservableCollection<Tram>();

        private Tram _selectedTram;
        public Tram SelectedTram
        {
            get => _selectedTram;
            set
            {
                _selectedTram = value;
                OnPropertyChanged();
                // Устанавливаем TramNumber и TramId
                NewIncident.TramNumber = value?.TramNumber ?? 0;
                NewIncident.TramId = value?.Id;
                (SaveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            }
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddIncidentViewModel(IncidentRepository incidentRepository, TramRepository tramRepository)
        {
            _incidentRepository = incidentRepository;
            _tramRepository = tramRepository;
            NewIncident = new Incident(); // Создаем пустой объект для новой записи

            SaveCommand = new RelayCommand(ExecuteSave, CanExecuteSave);
            CancelCommand = new RelayCommand(o => CloseWindow(o as Window, false));

            // Запускаем асинхронную загрузку трамваев
            Task.Run(LoadTramsAsync);
        }

        private async Task LoadTramsAsync()
        {
            var trams = await _tramRepository.GetAllAsync();
            Application.Current.Dispatcher.Invoke(() =>
            {
                AllTrams.Clear();
                foreach (var tram in trams.OrderBy(t => t.TramNumber))
                {
                    AllTrams.Add(tram);
                }
                // Выбираем первый по умолчанию, если есть
                SelectedTram = AllTrams.FirstOrDefault();
            });
        }

        private bool CanExecuteSave(object parameter)
        {
            // ✅ ИСПРАВЛЕНО: Проверяем, что объект трамвая выбран И есть описание
            return SelectedTram != null &&
                   !string.IsNullOrWhiteSpace(NewIncident.Description);
        }

        private async void ExecuteSave(object parameter)
        {
            // Обнуляем навигационное свойство перед сохранением, 
            // чтобы избежать ошибки отслеживания EF Core
            NewIncident.Tram = null;

            try
            {
                await _incidentRepository.AddAsync(NewIncident);
                await _incidentRepository.SaveChangesAsync();

                MessageBox.Show("Инцидент успешно зарегистрирован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                CloseWindow(parameter as Window, true);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении инцидента: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CloseWindow(Window window, bool result)
        {
            DialogResult = result;
            if (window != null)
            {
                window.DialogResult = result;
                window.Close();
            }
        }
    }
}