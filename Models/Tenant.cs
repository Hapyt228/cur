using Kursah.Core; // Для ViewModelBase/OnPropertyChanged
using System.ComponentModel.DataAnnotations;

namespace Kursah.Models
{
    public class Tenant : ViewModelBase // Наследуем для оповещения UI
    {
        private int _id;
        [Key]
        public int Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        private string _tenantName = string.Empty;
        public string TenantName
        {
            get => _tenantName;
            set { _tenantName = value; OnPropertyChanged(); }
        }

        private string _contactInfo = string.Empty;
        public string ContactInfo
        {
            get => _contactInfo;
            set { _contactInfo = value; OnPropertyChanged(); }
        }

        public Tenant Clone() => (Tenant)this.MemberwiseClone();

        private string _notes = string.Empty;
        public string Notes
        {
            get => _notes;
            set { _notes = value; OnPropertyChanged(); }
        }

        private double monthlyWorkHours;
        public double MonthlyWorkHours
        {
            get => monthlyWorkHours;
            set
            {
                monthlyWorkHours = value;
                OnPropertyChanged();
            }
        }


        private int _experienceYears;

        public int ExperienceYears
        {
            get => _experienceYears;
            set
            {
                _experienceYears = value;
                OnPropertyChanged();
            }
        }


    }
}