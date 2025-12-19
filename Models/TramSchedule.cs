using System;
using System.ComponentModel.DataAnnotations;

namespace Kursah.Models
{
    public class TramSchedule
    {
        public int Id { get; set; }

        // Связь с трамваем
        public int TramId { get; set; }
        public Tram Tram { get; set; }

        // Связь с маршрутом
        public int RouteId { get; set; }
        public RouteModel Route { get; set; }

        // Время смены
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

        // Удобное свойство для отображения длительности
        public double DurationHours => (EndTime - StartTime).TotalHours;
    }
}
