using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Win32;

namespace MivTziuah.ViewModels
{
    public class LayersInfoInputControlViewModel : ViewModelBase
    {
        private string _selectedProductType;
        private string _selectedFilePath;
        private string _additionalLayerText;

        public string SelectedProductType
        {
            get => _selectedProductType;
            set => SetProperty(ref _selectedProductType, value);
        }

        public string SelectedFilePath
        {
            get => _selectedFilePath;
            set => SetProperty(ref _selectedFilePath, value);
        }

        public string AdditionalLayerText
        {
            get => _additionalLayerText;
            set => SetProperty(ref _additionalLayerText, value);
        }

        public ObservableCollection<string> ProductTypes { get; }
        public ObservableCollection<LayerItem> Layers { get; }

        public ICommand BrowseFileCommand { get; }
        public ICommand AddLayerCommand { get; }
        public ICommand RemoveLayerCommand { get; }

        public LayersInfoInputControlViewModel()
        {
            // Initialize product types
            ProductTypes = new ObservableCollection<string>
            {
                "סימולטור",
                "מאמן"
            };

            // Initialize default layers
            Layers = new ObservableCollection<LayerItem>
            {
                new LayerItem { Name = "צמחייה (Vegetation)", IsChecked = false },
                new LayerItem { Name = "בניינים (Buildings)", IsChecked = false },
                new LayerItem { Name = "קירות (Walls)", IsChecked = false },
                new LayerItem { Name = "עמודי חשמל (Power Poles)", IsChecked = false },
                new LayerItem { Name = "עמודי תאורה (Light Poles)", IsChecked = false },
                new LayerItem { Name = "אנטנות (Antennas)", IsChecked = false }
            };

            BrowseFileCommand = new RelayCommand(o => BrowseFile());
            AddLayerCommand = new RelayCommand(o => AddLayer(), o => CanAddLayer());
            RemoveLayerCommand = new RelayCommand(o => RemoveLayer(o));

            // Set default message
            SelectedFilePath = "לא נבחר קובץ";
        }

        private void BrowseFile()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "בחר קובץ SHP",
                Filter = "SHP Files (*.shp)|*.shp",
                Multiselect = false
            };

            if (openFileDialog.ShowDialog() == true)
            {
                SelectedFilePath = openFileDialog.FileName;
            }
        }

        private void AddLayer()
        {
            if (!string.IsNullOrWhiteSpace(AdditionalLayerText))
            {
                Layers.Add(new LayerItem
                {
                    Name = AdditionalLayerText,
                    IsChecked = true,
                    IsCustom = true
                });
                AdditionalLayerText = string.Empty;
            }
        }

        private bool CanAddLayer()
        {
            return !string.IsNullOrWhiteSpace(AdditionalLayerText);
        }

        private void RemoveLayer(object parameter)
        {
            if (parameter is LayerItem layer && layer.IsCustom)
            {
                Layers.Remove(layer);
            }
        }
    }

    // Helper class to represent a layer item
    public class LayerItem : ViewModelBase
    {
        private bool _isChecked;
        private string _name;
        private bool _isCustom;

        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        public bool IsChecked
        {
            get => _isChecked;
            set => SetProperty(ref _isChecked, value);
        }

        public bool IsCustom
        {
            get => _isCustom;
            set => SetProperty(ref _isCustom, value);
        }
    }
}