using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace Kursah.Views
{
    public partial class AddEditTenantWindow : Window
    {
        public AddEditTenantWindow()
        {
            InitializeComponent();
        }

        private void LettersOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsLetter) && !e.Text.All(c => c == ' ' || c == '-');
        }

        private void DigitsOnly(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !e.Text.All(char.IsDigit);
        }
    }
}
