using Kursah.Core;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Для атрибута NotMapped
using System; // ✅ ДОБАВИТЬ ЭТОТ USING для ICloneable

namespace Kursah.Models
{
    public class Tram : ViewModelBase, ICloneable
    {
        private int _id;
        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private string _modelName = string.Empty;
        public string ModelName
        {
            get => _modelName;
            set { _modelName = value; OnPropertyChanged(); }
        }

        private int _tramNumber;
        public int TramNumber // Инвентарный номер трамвая
        {
            get => _tramNumber;
            set { _tramNumber = value; OnPropertyChanged(); }
        }

        private int _capacity; // Вместимость
        public int Capacity
        {
            get => _capacity;
            set { _capacity = value; OnPropertyChanged(); }
        }

        // --- Внешние ключи ---

        // ID Маршрута
        private int? _routeId;
        public int? RouteId
        {
            get => _routeId;
            set { _routeId = value; OnPropertyChanged(); }
        }

        // Навигационное свойство для Маршрута
        private RouteModel _route;
        public RouteModel Route
        {
            get => _route;
            set { _route = value; OnPropertyChanged(); }
        }

        private double _x; // Координата X на схеме
        public double X
        {
            get => _x;
            set { _x = value; OnPropertyChanged(); }
        }

        public void NotifyPropertyChange(string propertyName)
        {
            OnPropertyChanged(propertyName);
        }

        private double _y; // Координата Y на схеме
        public double Y
        {
            get => _y;
            set { _y = value; OnPropertyChanged(); }
        }

        private bool _isLate; // Статус опоздания
        public bool IsLate
        {
            get => _isLate;
            set { _isLate = value; OnPropertyChanged(); }
        }

        private double _speed; // Скорость
        public double Speed
        {
            get => _speed;
            set { _speed = value; OnPropertyChanged(); }
        }

        public object Clone()
        {
            return this.MemberwiseClone();
        }

        // ID Машинистаа
        private int? _tenantId;
        public int? TenantId
        {
            get => _tenantId;
            set { _tenantId = value; OnPropertyChanged(); }
        }

        // Навигационное свойство для Машинистаа
        private Tenant _tenant;
        public Tenant Tenant
        {
            get => _tenant;
            set { _tenant = value; OnPropertyChanged(); }
        }

      
        [NotMapped]
        public string CurrentRouteName => Route?.RouteName ?? "Не назначен";

        [NotMapped]
        public string CurrentTenantName => Tenant?.TenantName ?? "Нету водителя";
    }
}