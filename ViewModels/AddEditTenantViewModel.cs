using System.Windows.Input;
using Kursah.Core;
using Kursah.Models;
using System;
using System.Windows;

namespace Kursah.ViewModels
{
    public class AddEditTenantViewModel : ViewModelBase
    {
        // 1. Модель данных, которую мы будем создавать или редактировать
        public Tenant Tenant { get; }

        public string WindowTitle { get; }

        // Свойство для результата операции (true - сохранено, false - отменено)
        public bool? DialogResult { get; private set; }

        // 2. Команды
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // Конструктор принимает существующую Tenant (если редактируем) или новую
        public AddEditTenantViewModel(Tenant tenant = null)
        {
            // Если tenant == null, создаем новую модель для добавления
            Tenant = tenant ?? new Tenant();

            // Определяем заголовок
            WindowTitle = tenant == null ? "Добавить нового машиниста" : $"Редактировать машиниста {Tenant.Id}: {Tenant.TenantName}";

            // Инициализация команд
            SaveCommand = new RelayCommand(o => ExecuteSave(o));
            CancelCommand = new RelayCommand(o => ExecuteCancel(o));
        }

        // 3. Логика команд

        private void ExecuteSave(object parameter)
        {
            // Минимум валидации: проверяем, что имя машинистаа не пустое
            if (string.IsNullOrWhiteSpace(Tenant.TenantName))
            {
                MessageBox.Show("Название машиниста не может быть пустым.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(Tenant.TenantName))
            {
                MessageBox.Show("Имя машиниста обязательно и должно содержать только буквы.");
                return;
            }
            if (string.IsNullOrWhiteSpace(Tenant.ContactInfo) || !Tenant.ContactInfo.All(char.IsDigit))
            {
                MessageBox.Show("Контакты машиниста должны содержать только цифры.");
                return;
            }


            // Устанавливаем результат и закрываем окно
            DialogResult = true;
            CloseWindow(parameter as Window);
        }

        private void ExecuteCancel(object parameter)
        {
            // Устанавливаем результат (отмена) и закрываем окно
            DialogResult = false;
            CloseWindow(parameter as Window);
        }

        private void CloseWindow(Window window)
        {
            if (window != null)
            {
                window.DialogResult = DialogResult;
                window.Close();
            }
        }
    }
}