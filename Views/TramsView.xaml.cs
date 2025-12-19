using Kursah.ViewModels;
using System.Windows;
using System.Windows.Controls; // ✅ UserControl находится здесь
using System.Windows.Input;

namespace Kursah.Views
{
    // 🚨 ИСПРАВЛЕНИЕ 1: Базовый класс должен быть UserControl
    public partial class TramsView : UserControl
    {
        public TramsView()
        {
            InitializeComponent();

            // 🚨 ИСПРАВЛЕНИЕ 2: Загрузка данных при старте
            // Мы вызываем команду загрузки, когда представление полностью загружено.
            this.Loaded += TramsView_Loaded;
        }

        private void TramsView_Loaded(object sender, RoutedEventArgs e)
        {
            // Проверяем, что DataContext установлен и является TramsViewModel
            if (this.DataContext is TramsViewModel viewModel)
            {
                // Вызываем команду, которая загрузит данные из базы
                if (viewModel.LoadTramsCommand.CanExecute(null))
                {
                    viewModel.LoadTramsCommand.Execute(null);
                }
            }
        }
    }
}