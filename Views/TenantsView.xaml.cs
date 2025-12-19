using Kursah.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Kursah.Views
{
    public partial class TenantsView : UserControl
    {
        public TenantsView()
        {
            InitializeComponent();

            // Подписываемся на событие Loaded
            this.Loaded += TenantsView_Loaded;
        }

        private void TenantsView_Loaded(object sender, RoutedEventArgs e)
        {
            // Проверяем DataContext
            if (this.DataContext is TenantsViewModel viewModel)
            {
                // Вызываем команду загрузки при показе View
                if (viewModel.LoadTenantsCommand.CanExecute(null))
                {
                    viewModel.LoadTenantsCommand.Execute(null);
                }
            }
        }
    }
}