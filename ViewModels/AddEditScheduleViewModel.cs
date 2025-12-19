using Kursah.Core;
using Kursah.Models;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Kursah.ViewModels
{
    public class AddEditScheduleViewModel : ViewModelBase
    {
        public TramSchedule Schedule { get; }

        public ObservableCollection<Tram> AllTrams { get; }
        public ObservableCollection<RouteModel> AllRoutes { get; }

        public ObservableCollection<Tram> FilteredTrams { get; } = new();


        public Tram SelectedTram
        {
            get => AllTrams.FirstOrDefault(t => t.Id == Schedule.TramId);
            set
            {
                Schedule.TramId = value?.Id ?? 0;
                OnPropertyChanged();
            }
        }

        public RouteModel SelectedRoute
        {
            get => AllRoutes.FirstOrDefault(r => r.Id == Schedule.RouteId);
            set
            {
                Schedule.RouteId = value?.Id ?? 0;
                OnPropertyChanged();

                UpdateFilteredTrams();

                // если текущий выбранный трамвай не относится к этому маршруту – сбросить
                if (!FilteredTrams.Any(t => t.Id == Schedule.TramId))
                {
                    Schedule.TramId = 0;
                    OnPropertyChanged(nameof(SelectedTram));
                }
            }
        }

        private void UpdateFilteredTrams()
        {
            FilteredTrams.Clear();

            var routeId = Schedule.RouteId;

            foreach (var tram in AllTrams.Where(t => t.RouteId == routeId))
                FilteredTrams.Add(tram);
        }



        public DateTime StartTime
        {
            get => Schedule.StartTime;
            set
            {
                Schedule.StartTime = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DurationHours));
            }
        }

        public DateTime EndTime
        {
            get => Schedule.EndTime;
            set
            {
                Schedule.EndTime = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(DurationHours));
            }
        }

        public double DurationHours => Schedule.DurationHours;

        public bool? DialogResult { get; private set; }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        public AddEditScheduleViewModel(TramSchedule schedule,
                                        ObservableCollection<Tram> allTrams,
                                        ObservableCollection<RouteModel> allRoutes)
        {
            Schedule = schedule;
            AllTrams = allTrams;
            AllRoutes = allRoutes;

            // Инициализация выбранных значений
            if (Schedule.TramId > 0)
                SelectedTram = AllTrams.FirstOrDefault(t => t.Id == Schedule.TramId);

            if (Schedule.RouteId > 0)
                SelectedRoute = AllRoutes.FirstOrDefault(r => r.Id == Schedule.RouteId);
            UpdateFilteredTrams();


            if (Schedule.StartTime == default)
                Schedule.StartTime = DateTime.Today.AddHours(6);
            if (Schedule.EndTime == default)
                Schedule.EndTime = DateTime.Today.AddHours(10);

            SaveCommand = new RelayCommand(ExecuteSave, CanSave);
            CancelCommand = new RelayCommand(ExecuteCancel);
        }

        private bool CanSave(object parameter)
        {
            if (SelectedTram == null || SelectedRoute == null)
                return false;

            // Дата и время должны быть заданы
            if (StartTime == null || EndTime == null)
                return false;

            // Время окончания строго позже начала
            if (EndTime <= StartTime)
                return false;

            return true;
        }


        private void ExecuteSave(object parameter)
        {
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
