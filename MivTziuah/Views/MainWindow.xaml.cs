using System.Windows;
using MivTziuah.ViewModels;

namespace MivTziuah.Views
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }
    }
}