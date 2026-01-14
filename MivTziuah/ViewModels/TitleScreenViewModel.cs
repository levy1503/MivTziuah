using System.Windows;
using System.Windows.Input;
using MivTziuah.Views;

namespace MivTziuah.ViewModels
{
    /// <summary>
    /// ViewModel for the TitleScreen
    /// </summary>
    public class TitleScreenViewModel : ViewModelBase
    {
        private string _projectTitle;

        public string ProjectTitle
        {
            get => _projectTitle;
            set => SetProperty(ref _projectTitle, value);
        }

        public ICommand StartCommand { get; }

        public TitleScreenViewModel()
        {
            ProjectTitle = "MivTziuah";
            StartCommand = new RelayCommand(OnStart);
        }

        /// <summary>
        /// Handles the Start button click - opens MainWindow and closes TitleScreen
        /// </summary>
        private void OnStart(object parameter)
        {
            // Create and show the MainWindow
            var mainWindow = new MainWindow();
            Application.Current.MainWindow = mainWindow; // Add this line!
            mainWindow.Show();

            // Close the TitleScreen
            if (parameter is Window window)
            {
                window.Close();
            }
        }
    }
}