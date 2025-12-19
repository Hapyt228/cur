using Kursah.Data;
using Kursah.Data.Interfaces;
using Kursah.Data.Repositories;
using Kursah.ViewModels;
using Kursah.Views;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Windows;
using Курсач.Services;

namespace Kursah
{
    public partial class App : Application
    {
        private readonly IHost _host;

        public IHost Host => _host;

        public App()
        {
            // 1. Создание хоста и настройка сервисов
            _host = Microsoft.Extensions.Hosting.Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    ConfigureServices(services);
                })
                .Build();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            // 2. Настройка DbContext
            services.AddDbContext<RentalDbContext>(options =>
            {
                options.UseSqlite("Data Source=KursahRental.db");
            });
            
            // 3. Регистрация Репозиториев (Scoped)
            services.AddScoped<TenantRepository>();
            services.AddScoped<RouteRepository>();
            services.AddScoped<TramRepository>();
            services.AddScoped<IncidentRepository>();

            // ✅ ИСПРАВЛЕНИЕ: Добавьте регистрацию IncidentRepository
            services.AddScoped<IncidentRepository>();

          
            services.AddSingleton<MainViewModel>();
            // Все остальные ViewModels (Transient - правильно для дочерних ViewModels)
            services.AddTransient<MonitoringViewModel>();
            services.AddTransient<RoutesViewModel>();
            services.AddTransient<TenantsViewModel>();
            services.AddTransient<TramsViewModel>();

            services.AddTransient<IncidentsViewModel>();

            services.AddTransient<AddEditTramViewModel>();
            services.AddTransient<AddEditTenantViewModel>(); // Если она есть
            services.AddTransient<AddRouteViewModel>(); // Если она есть
            services.AddTransient<AssignRouteViewModel>(); // Если она есть
            services.AddTransient<IncidentsViewModel>();
            services.AddTransient<AddEditIncidentViewModel>();
            services.AddTransient<ReportsViewModel>();

            services.AddScoped<TramScheduleRepository>();
            services.AddTransient<SchedulesViewModel>();
            services.AddScoped<WorkHoursService>();



            // 5. Регистрация MainWindow
            services.AddSingleton<MainWindow>(s => new MainWindow()
            {
                DataContext = s.GetRequiredService<MainViewModel>()
            });
        }



        // 6. Запуск приложения через DI
        protected override async void OnStartup(StartupEventArgs e)
        {
            await _host.StartAsync();

            // Создаем миграции (если их нет)
            using (var scope = _host.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<RentalDbContext>();
                dbContext.Database.Migrate();
            }

            _host.Services.GetRequiredService<MainWindow>().Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            using (_host)
            {
                await _host.StopAsync();
            }
            base.OnExit(e);
        }
    }
}