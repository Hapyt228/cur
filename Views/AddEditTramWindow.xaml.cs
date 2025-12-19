using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Kursah.Views
{
    public partial class AddEditTramWindow : Window
    {
        public AddEditTramWindow()
        {
            InitializeComponent();
        }

        private void DigitsOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }
    }
}
