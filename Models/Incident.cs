using Kursah.Core; // Для ViewModelBase
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Для NotMapped
using System.Collections.Generic; // Для навигационных свойств

namespace Kursah.Models
{
    // Должен реализовывать ICloneable для паттерна редактирования
    public class Incident : ViewModelBase, ICloneable 
    {
        // 1. Основные свойства
        private int _id;
        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private DateTime _incidentDate = DateTime.Now;
        public DateTime IncidentDate
        {
            get => _incidentDate;
            set { _incidentDate = value; OnPropertyChanged(); }
        }
        
        private string _description = string.Empty;
        public string Description
        {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }
        
        // ✅ НЕДОСТАЮЩЕЕ СВОЙСТВО
        private string _criticality = "Низкая"; // По умолчанию
        public string Criticality 
        {
            get => _criticality;
            set { _criticality = value; OnPropertyChanged(); }
        }

        // 2. Связь с Tram (Foreign Key)
        private int? _tramId; 
        public int? TramId
        {
            get => _tramId;
            set { _tramId = value; OnPropertyChanged(); }
        }

        public string DriverName
        {
            get
            {
                return Tram?.Tenant?.TenantName ?? "—";
            }
        }



        // Навигационное свойство для EF Core
        private Tram _tram;
        public Tram Tram
        {
            get => _tram;
            set { _tram = value; OnPropertyChanged(); }
        }

        private int _tramNumber;
        public int TramNumber // Инвентарный номер трамвая
        {
            get => _tramNumber;
            set { _tramNumber = value; OnPropertyChanged(); }
        }

        // 3. Метод для клонирования (используется для редактирования)
        public object Clone()
        {
            return new Incident
            {
                Id = this.Id,
                IncidentDate = this.IncidentDate,
                Description = this.Description,
                Criticality = this.Criticality,
                TramId = this.TramId,
                TramNumber = this.TramNumber,
                // Навигационное свойство Tram не копируем, оно будет установлено в ViewModel при сохранении
            };
        }

        // ✅ ДОБАВЛЕНО: Копирует свойства из клона обратно в текущий объект (для обновления UI)
        public void CopyPropertiesFrom(Incident source)
        {
            this.IncidentDate = source.IncidentDate;
            this.Description = source.Description;
            this.Criticality = source.Criticality;
            this.TramId = source.TramId;

            // Обновляем навигационное свойство, чтобы DataGrid обновил колонку Tram
            this.Tram = source.Tram;
            this.TramNumber = source.TramNumber;
        }
    }
}