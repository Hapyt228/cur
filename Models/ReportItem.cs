// ReportItem.cs
using Kursah.Core;

namespace Kursah.Models
{
    // Класс, представляющий одну строку в сводном отчете
    public class ReportItem : ViewModelBase
    {
        // Категория, например: "Поломка"
        public string Category { get; set; }

        // Общее количество инцидентов в этой категории
        public int TotalCount { get; set; }

        // Доля этой категории от общего числа, например: "25.5%"
        public string Percentage { get; set; }
    }
}