using Kursah.Core; // Для ViewModelBase
using System.Collections.Generic;

namespace Kursah.Models
{
    // Используем RouteModel вместо Route, чтобы избежать конфликта имен WPF
    public class RouteModel : ViewModelBase
    {
        private int _id;
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }
        private string _routeName = string.Empty; // 🚨 ИСПРАВЛЕНО
        public string RouteName
        {
            get => _routeName;
            set { _routeName = value; OnPropertyChanged(); }
        }

        private string _description = string.Empty; // 🚨 ИСПРАВЛЕНО
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

       public RouteModel Clone() => (RouteModel)this.MemberwiseClone();

        // Навигационное свойство для EF Core: Коллекция трамваев
        public ICollection<Tram> Trams { get; set; } = new List<Tram>();
    }
}