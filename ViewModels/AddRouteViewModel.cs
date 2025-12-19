using System.Windows.Input;
using Kursah.Core;
using Kursah.Models;
using System;
using System.Windows; // Для DialogResult

namespace Kursah.ViewModels
{
    public class AddRouteViewModel : ViewModelBase
    {
        // 1. Модель данных, которую мы будем создавать или редактировать
        public RouteModel Route { get; }

        // Свойство для заголовка окна (Добавить/Редактировать)
        public string WindowTitle { get; }

        // Свойство для результата операции (true - сохранено, false - отменено)
        public bool? DialogResult { get; private set; }

        // 2. Команды
        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        // Конструктор принимает существующую RouteModel (если редактируем) или новую
        public AddRouteViewModel(RouteModel route = null)
        {
            // Если route == null, создаем новую модель для добавления
            Route = route ?? new RouteModel();

            // Определяем заголовок
            WindowTitle = route == null ? "Добавить новый маршрут" : $"Редактировать маршрут {Route.Id}: {Route.RouteName}";

            // Инициализация команд
            SaveCommand = new RelayCommand(o => ExecuteSave(o));
            CancelCommand = new RelayCommand(o => ExecuteCancel(o));
        }

        // 3. Логика команд

        private void ExecuteSave(object parameter)
        {
            // Минимум валидации: проверяем, что имя маршрута не пустое
            if (string.IsNullOrWhiteSpace(Route.RouteName))
            {
                MessageBox.Show("Название маршрута не может быть пустым.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Error);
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

        // Вспомогательный метод для закрытия окна
        private void CloseWindow(Window window)
        {
            if (window != null)
            {
                // Устанавливаем DialogResult окна WPF и закрываем его
                window.DialogResult = DialogResult;
                window.Close();
            }
        }
    }
}