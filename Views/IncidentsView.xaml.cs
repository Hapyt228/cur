using Kursah.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace Kursah.Views
{
    public partial class IncidentsView : UserControl
    {
        public IncidentsView()
        {
            InitializeComponent();
            this.Loaded += IncidentsView_Loaded;
        }

        private void IncidentsView_Loaded(object sender, RoutedEventArgs e)
        {
            // Вызываем команду загрузки данных при показе View
            if (this.DataContext is IncidentsViewModel viewModel)
            {
                if (viewModel.LoadIncidentsCommand.CanExecute(null))
                {
                    viewModel.LoadIncidentsCommand.Execute(null);
                }
            }
        }
    }
}