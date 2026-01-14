using System.Windows;

namespace MivTziuah.Views
{
    public partial class AddModelDialog : Window
    {
        public string ModelName { get; private set; }
        public string Coordinates { get; private set; }
        public bool IsTamar { get; private set; }

        public AddModelDialog()
        {
            InitializeComponent();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ModelNameTextBox.Text))
            {
                MessageBox.Show("אנא הזן שם מודל", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(CoordinatesTextBox.Text))
            {
                MessageBox.Show("אנא הזן קואורדינטות", "שגיאה", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            ModelName = ModelNameTextBox.Text;
            Coordinates = CoordinatesTextBox.Text;
            IsTamar = IsTamarCheckBox.IsChecked ?? false;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}