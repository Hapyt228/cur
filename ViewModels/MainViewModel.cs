using Kursah.Core;
using Kursah.Views;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Kursah.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        private readonly MonitoringViewModel _monitoringVM;
        private readonly RoutesViewModel _routesVM;
        private readonly TenantsViewModel _tenantsVM;
        private readonly TramsViewModel _tramsVM;
        private readonly IncidentsViewModel _incidentsVM;
        private readonly IServiceProvider _serviceProvider;
        public MonitoringViewModel MonitoringVM => _monitoringVM;


        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set
            {
                _currentView = value;
                OnPropertyChanged();
            }
        }

        private bool _isOnDashboard = true;
        public bool IsOnDashboard
        {
            get => _isOnDashboard;
            set
            {
                if (_isOnDashboard != value)
                {
                    _isOnDashboard = value;
                    OnPropertyChanged();
                }
            }
        }


        private bool _isAdmin;
        public bool IsAdmin
        {
            get => _isAdmin;
            set
            {
                if (_isAdmin == value) return;
                _isAdmin = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(WelcomeText));
                OnPropertyChanged(nameof(SubWelcomeText));
            }

        }

        public string WelcomeText =>
    IsAdmin ? "Добро пожаловать, диспетчер!" : "Добро пожаловать!";

        public string SubWelcomeText =>
            IsAdmin
                ? "Хорошей работы!"
                : "Для доступа к функциям администрирования войдите как администратор.";

        public ICommand LoginAsAdminCommand { get; set; }

        public ICommand ShowMonitoringViewCommand { get; set; }
        public ICommand ShowRoutesViewCommand { get; set; }
        public ICommand ShowTenantsViewCommand { get; set; }
        public ICommand ShowTramsViewCommand { get; set; }
        public ICommand RegisterIncidentCommand { get; set; }
        public ICommand ShowIncidentsViewCommand { get; set; }
        public ICommand ShowReportsViewCommand { get; set; }

        public ICommand ShowDashboardViewCommand { get; set; }

        private readonly SchedulesViewModel _schedulesVM;
        public ICommand ShowSchedulesViewCommand { get; set; }



        public MainViewModel(MonitoringViewModel monitoringVM, RoutesViewModel routesVM, TenantsViewModel tenantsVM, TramsViewModel tramsVM, IncidentsViewModel incidentsVM, IServiceProvider serviceProvider, SchedulesViewModel schedulesVM)
        {
            _monitoringVM = monitoringVM;
            _routesVM = routesVM;
            _tenantsVM = tenantsVM;
            _tramsVM = tramsVM;
            _incidentsVM = incidentsVM;
            _serviceProvider = serviceProvider;
            _serviceProvider = serviceProvider;
            _schedulesVM = schedulesVM;

            ShowDashboardViewCommand = new RelayCommand(_ => IsOnDashboard = true);

            ShowMonitoringViewCommand = new RelayCommand(o => { CurrentView = _monitoringVM; IsOnDashboard = false; });
            ShowRoutesViewCommand = new RelayCommand(o => { CurrentView = _routesVM; IsOnDashboard = false; });
            ShowTenantsViewCommand = new RelayCommand(o => { CurrentView = _tenantsVM; IsOnDashboard = false; });
            ShowTramsViewCommand = new RelayCommand(o => { CurrentView = _tramsVM; IsOnDashboard = false; });
            ShowIncidentsViewCommand = new RelayCommand(o => { CurrentView = _incidentsVM; IsOnDashboard = false; });
            ShowReportsViewCommand = new RelayCommand(ExecuteShowReport);
            LoginAsAdminCommand = new RelayCommand(ExecuteLoginAsAdmin);
            ShowSchedulesViewCommand = new RelayCommand(o => { CurrentView = _schedulesVM; IsOnDashboard = false; });



            ShowMonitoringViewCommand = new RelayCommand(_ =>
            {
                IsOnDashboard = false;
                CurrentView = _monitoringVM;
            });

        }

       

        private void ExecuteShowReport(object obj)
        {
            CurrentView = _serviceProvider.GetRequiredService<ReportsViewModel>();
            IsOnDashboard = false;
        }


        private void ExecuteLoginAsAdmin(object parameter)
        {
            // Самый простой вариант: спрашиваем пароль в окне
            var password = Microsoft.VisualBasic.Interaction.InputBox(
                "Введите пароль администратора:",
                "Авторизация администратора");

            if (password == "admin123") // придумай свой пароль
            {
                IsAdmin = true;
                OnPropertyChanged(nameof(IsAdmin));
                MessageBox.Show("Вход выполнен. Открыт доступ администратора.",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Неверный пароль.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }



    }
}