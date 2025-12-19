using Microsoft.EntityFrameworkCore;
using Kursah.Models;

namespace Kursah.Data
{
    public class RentalDbContext : DbContext
    {
        // 1. Конструктор для передачи опций (нужен для миграций и DI)
        public RentalDbContext(DbContextOptions<RentalDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Tram>()
         .HasKey(t => t.Id);

            // Включаем автоинкремент
            modelBuilder.Entity<Tram>()
                .Property(t => t.Id)
                .ValueGeneratedOnAdd();

            // Настройка внешнего ключа к RouteModel (один-ко-многим)
            modelBuilder.Entity<Tram>()
                .HasOne(t => t.Route) // У трамвая есть один маршрут
                .WithMany() // У маршрута может быть много трамваев
                .HasForeignKey(t => t.RouteId);

            // Настройка внешнего ключа к Tenant (один-ко-многим)
            modelBuilder.Entity<Tram>()
                .HasOne(t => t.Tenant) // У трамвая есть один машиниста
                .WithMany() // У машинистаа может быть много трамваев
                .HasForeignKey(t => t.TenantId);

            // Настройка RouteModel
            modelBuilder.Entity<RouteModel>()
                .HasKey(r => r.Id);

            modelBuilder.Entity<RouteModel>()
                .Property(r => r.Id)
                .ValueGeneratedOnAdd();


            // 3. Возвращаем настройку для базы данных:
            // Сразу после сидинга, мы СНОВА включаем автоматическую генерацию для ВСЕХ НОВЫХ записей
            modelBuilder.Entity<RouteModel>()
                .Property(r => r.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Tenant>()
               .HasKey(t => t.Id);

            modelBuilder.Entity<Tenant>()
                .Property(t => t.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Incident>()
            .HasKey(i => i.Id);

            modelBuilder.Entity<Incident>()
                .Property(i => i.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Incident>()
                 .HasOne(i => i.Tram)
                 .WithMany()
                 .HasForeignKey(i => i.TramId)
                 .IsRequired(false);

            modelBuilder.Entity<Incident>()
        .HasKey(i => i.Id);

            modelBuilder.Entity<Incident>()
                .Property(i => i.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Incident>()
        .HasOne(i => i.Tram)
        .WithMany() // Или WithMany(t => t.Incidents) если вы добавите коллекцию в Tram
        .HasForeignKey(i => i.TramId)
        .IsRequired(false);

            modelBuilder.Entity<TramSchedule>()
    .HasOne(ts => ts.Tram)
    .WithMany()              // пока без коллекции расписаний в Tram
    .HasForeignKey(ts => ts.TramId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TramSchedule>()
                .HasOne(ts => ts.Route)
                .WithMany()              // пока без коллекции расписаний в RouteModel
                .HasForeignKey(ts => ts.RouteId)
                .OnDelete(DeleteBehavior.Cascade);



        }

        // 2. ✅ ДОБАВЛЕННЫЙ КОНСТРУКТОР БЕЗ ПАРАМЕТРОВ
        // Позволяет создавать контекст через 'new RentalDbContext()'
        public RentalDbContext() : base()
        {
        }

        // 3. DbSet'ы — коллекции, соответствующие таблицам в БД
        public DbSet<Tram> Trams { get; set; }
        public DbSet<RouteModel> Routes { get; set; } // Используем RouteModel
        public DbSet<Tenant> Tenants { get; set; }

        public DbSet<TramSchedule> TramSchedules { get; set; }

        public DbSet<Incident> Incidents { get; set; }

        // 4. Настройка подключения к SQLite (используется при вызове конструктора без параметров)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Указываем путь к файлу базы данных SQLite
                optionsBuilder.UseSqlite("Data Source=KursahRental.db");
            }
        }
    }
}