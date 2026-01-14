using MivTziuah.Models;
using MivTziuah.Views;
using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace MivTziuah.ViewModels
{
    public class ModelInfoInputControlViewModel : ViewModelBase
    {
        private ObservableCollection<DekelModel> _models;

        public ObservableCollection<DekelModel> Models
        {
            get => _models;
            set => SetProperty(ref _models, value);
        }

        public ICommand AddModelCommand { get; }
        public ICommand DeleteModelCommand { get; }

        public ModelInfoInputControlViewModel()
        {
            Models = new ObservableCollection<DekelModel>();

            AddModelCommand = new RelayCommand(o => AddModel());
            DeleteModelCommand = new RelayCommand(o => DeleteModel(o));
        }

        private void AddModel()
        {
            try
            {
                var dialog = new AddModelDialog
                {
                    Owner = Application.Current.MainWindow
                };

                if (dialog.ShowDialog() == true)
                {
                    // Make sure we're on the UI thread
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        var newModel = new DekelModel(
                            dialog.ModelName,
                            dialog.Coordinates,
                            dialog.IsTamar
                        );

                        Models.Add(newModel);
                    });

                    MessageBox.Show("מודל נוסף בהצלחה!", "הצלחה", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"שגיאה: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}",
                    "שגיאה", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteModel(object parameter)
        {
            if (parameter is DekelModel model)
            {
                Models.Remove(model);
            }
        }
    }
}