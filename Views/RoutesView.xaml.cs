using Kursah.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input; // ✅ Добавляем, чтобы использовать ICommand

namespace Kursah.Views
{
    public partial class RoutesView : UserControl
    {
        public RoutesView()
        {
            InitializeComponent();
            // 1. Подписываемся на событие загрузки представления
            this.Loaded += RoutesView_Loaded;
        }

        private void RoutesView_Loaded(object sender, RoutedEventArgs e)
        {
            // 2. Проверяем, что DataContext установлен и является RoutesViewModel
            if (this.DataContext is RoutesViewModel viewModel)
            {
                // 3. Вызываем команду загрузки данных из базы
                if (viewModel.LoadRoutesCommand != null && viewModel.LoadRoutesCommand.CanExecute(null))
                {
                    viewModel.LoadRoutesCommand.Execute(null);
                }
            }

            var window = Window.GetWindow(this);
            if (window?.DataContext is MainViewModel mainVm)
            {
                // при изменении IsAdmin обновляем видимость колонки
                mainVm.PropertyChanged += (s, args) =>
                {
                    if (args.PropertyName == nameof(MainViewModel.IsAdmin))
                        UpdateIdColumnVisibility(mainVm);
                };

                UpdateIdColumnVisibility(mainVm);
            }

            // 4. НЕ отписываемся от Loaded, чтобы данные обновлялись при каждом переключении вкладки!
        }

        private void UpdateIdColumnVisibility(MainViewModel vm)
        {
            IdColumn.Visibility = vm.IsAdmin ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}