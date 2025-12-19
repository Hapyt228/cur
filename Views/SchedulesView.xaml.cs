using System.Windows;
using System.Windows.Controls;
using Kursah.ViewModels;

namespace Kursah.Views
{
    public partial class SchedulesView : UserControl
    {
        public SchedulesView()
        {
            InitializeComponent();
            Loaded += SchedulesView_Loaded;
        }

        private void SchedulesView_Loaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is SchedulesViewModel vm &&
                vm.LoadSchedulesCommand != null &&
                vm.LoadSchedulesCommand.CanExecute(null))
            {
                vm.LoadSchedulesCommand.Execute(null);
            }
        }
    }
}
