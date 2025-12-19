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
    public class ReportsViewModel : ViewModelBase
    {
        private readonly IServiceProvider _serviceProvider;
        // ✅ Свойство WindowTitle для привязки в XAML
        public string WindowTitle { get; } = "Отчеты по инцидентам";

        private DateTime _startDate = DateTime.Today.AddMonths(-1);
        public DateTime StartDate
        {
            get => _startDate;
            set { _startDate = value; OnPropertyChanged(); (GenerateReportCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        private DateTime _endDate = DateTime.Today;
        public DateTime EndDate
        {
            get => _endDate;
            set { _endDate = value; OnPropertyChanged(); (GenerateReportCommand as RelayCommand)?.RaiseCanExecuteChanged(); }
        }

        // ✅ Коллекция для DataGrid в XAML
        public ObservableCollection<Incident> ReportIncidents { get; set; } = new ObservableCollection<Incident>();

        public ICommand GenerateReportCommand { get; }

        public ReportsViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            GenerateReportCommand = new RelayCommand(async o => await ExecuteGenerateReport(), CanExecuteGenerateReport);

            // Автоматическая генерация отчета при открытии
            Task.Run(ExecuteGenerateReport);
        }

        private bool CanExecuteGenerateReport(object obj)
        {
            // Проверка, что начальная дата не позже конечной
            return StartDate <= EndDate;
        }

        private async Task ExecuteGenerateReport()
        {
            if (!CanExecuteGenerateReport(null)) return;

            Application.Current.Dispatcher.Invoke(() => ReportIncidents.Clear());

            using (var scope = _serviceProvider.CreateScope())
            {
                var incidentRepository = scope.ServiceProvider.GetRequiredService<IncidentRepository>();

                // Загружаем все инциденты, включая связанный трамвай
                var allIncidents = await incidentRepository.GetAllIncludingAsync(i => i.Tram);

                // Добавляем 1 день к конечной дате, чтобы включить весь день EndDate
                var endDateExclusive = EndDate.AddDays(1).Date;

                // Фильтрация в памяти по дате
                var filteredIncidents = allIncidents
                    .Where(i => i.IncidentDate.Date >= StartDate.Date && i.IncidentDate.Date < endDateExclusive)
                    .OrderBy(i => i.IncidentDate)
                    .ToList();

                Application.Current.Dispatcher.Invoke(() =>
                {
                    if (!filteredIncidents.Any())
                    {
                        MessageBox.Show("Инцидентов за выбранный период не найдено.", "Результат", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        // Сообщение об успешном формировании (как на скриншоте)
                        MessageBox.Show($"Отчет успешно сформирован. Всего инцидентов: {filteredIncidents.Count}", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    // Заполнение ObservableCollection для DataGrid
                    foreach (var incident in filteredIncidents)
                    {
                        ReportIncidents.Add(incident);
                    }
                });
            }
        }
    }
}