using System.Collections.Generic;
using System.Windows.Input;
using System.Windows.Media;

namespace MivTziuah.ViewModels
{
    public class MainWindowViewModel : ViewModelBase
    {
        private object _currentView;
        private int _currentViewIndex;
        private List<ViewInfo> _views;

        // Step 1 Properties
        private Brush _step1Fill;
        private Brush _step1Stroke;
        private Brush _step1TextColor;
        private Color _step1LineColor;

        // Step 2 Properties
        private Brush _step2Fill;
        private Brush _step2Stroke;
        private Brush _step2TextColor;
        private Color _step2LineColor;

        // Step 3 Properties
        private Brush _step3Fill;
        private Brush _step3Stroke;
        private Brush _step3TextColor;
        private Color _step3LineColor;

        // Step 4 Properties
        private Brush _step4Fill;
        private Brush _step4Stroke;
        private Brush _step4TextColor;

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        // Step 1 Properties
        public Brush Step1Fill
        {
            get => _step1Fill;
            set => SetProperty(ref _step1Fill, value);
        }
        public Brush Step1Stroke
        {
            get => _step1Stroke;
            set => SetProperty(ref _step1Stroke, value);
        }
        public Brush Step1TextColor
        {
            get => _step1TextColor;
            set => SetProperty(ref _step1TextColor, value);
        }
        public Color Step1LineColor
        {
            get => _step1LineColor;
            set => SetProperty(ref _step1LineColor, value);
        }

        // Step 2 Properties
        public Brush Step2Fill
        {
            get => _step2Fill;
            set => SetProperty(ref _step2Fill, value);
        }
        public Brush Step2Stroke
        {
            get => _step2Stroke;
            set => SetProperty(ref _step2Stroke, value);
        }
        public Brush Step2TextColor
        {
            get => _step2TextColor;
            set => SetProperty(ref _step2TextColor, value);
        }
        public Color Step2LineColor
        {
            get => _step2LineColor;
            set => SetProperty(ref _step2LineColor, value);
        }

        // Step 3 Properties
        public Brush Step3Fill
        {
            get => _step3Fill;
            set => SetProperty(ref _step3Fill, value);
        }
        public Brush Step3Stroke
        {
            get => _step3Stroke;
            set => SetProperty(ref _step3Stroke, value);
        }
        public Brush Step3TextColor
        {
            get => _step3TextColor;
            set => SetProperty(ref _step3TextColor, value);
        }
        public Color Step3LineColor
        {
            get => _step3LineColor;
            set => SetProperty(ref _step3LineColor, value);
        }

        // Step 4 Properties
        public Brush Step4Fill
        {
            get => _step4Fill;
            set => SetProperty(ref _step4Fill, value);
        }
        public Brush Step4Stroke
        {
            get => _step4Stroke;
            set => SetProperty(ref _step4Stroke, value);
        }
        public Brush Step4TextColor
        {
            get => _step4TextColor;
            set => SetProperty(ref _step4TextColor, value);
        }

        public ICommand NextViewCommand { get; }
        public ICommand PreviousViewCommand { get; }

        public MainWindowViewModel()
        {
            // Initialize all views with their names
            _views = new List<ViewInfo>
            {
                new ViewInfo("מידע על המבצע", new OperationInfoInputControlViewModel()),
                new ViewInfo("שכבות", new LayersInfoInputControlViewModel()),
                new ViewInfo("מודלים", new ModelInfoInputControlViewModel()),
                new ViewInfo("הערות נוספות", new ExtraNotesInputControlViewModel())
            };

            _currentViewIndex = 0;

            NextViewCommand = new RelayCommand(o => NextView(), o => CanGoNext());
            PreviousViewCommand = new RelayCommand(o => PreviousView(), o => CanGoPrevious());

            // Set default view
            UpdateCurrentView();
        }

        private void NextView()
        {
            if (CanGoNext())
            {
                _currentViewIndex++;
                UpdateCurrentView();
            }
        }

        private void PreviousView()
        {
            if (CanGoPrevious())
            {
                _currentViewIndex--;
                UpdateCurrentView();
            }
        }

        private void UpdateCurrentView()
        {
            CurrentView = _views[_currentViewIndex].ViewModel;
            UpdateStepIndicators();
        }

        private void UpdateStepIndicators()
        {
            var completedBrush = new SolidColorBrush(Color.FromRgb(76, 175, 80)); // Green
            var completedStroke = new SolidColorBrush(Color.FromRgb(56, 142, 60)); // Dark Green
            var completedText = new SolidColorBrush(Colors.White);
            var completedLineColor = Color.FromRgb(76, 175, 80); // Green

            var incompleteBrush = new SolidColorBrush(Color.FromRgb(66, 66, 66)); // Gray
            var incompleteStroke = new SolidColorBrush(Color.FromRgb(97, 97, 97)); // Light Gray
            var incompleteText = new SolidColorBrush(Color.FromRgb(158, 158, 158)); // Light Gray Text
            var incompleteLineColor = Color.FromRgb(97, 97, 97); // Gray

            // Step 1
            if (_currentViewIndex >= 0)
            {
                Step1Fill = completedBrush;
                Step1Stroke = completedStroke;
                Step1TextColor = completedText;
                Step1LineColor = _currentViewIndex >= 1 ? completedLineColor : incompleteLineColor;
            }
            else
            {
                Step1Fill = incompleteBrush;
                Step1Stroke = incompleteStroke;
                Step1TextColor = incompleteText;
                Step1LineColor = incompleteLineColor;
            }

            // Step 2
            if (_currentViewIndex >= 1)
            {
                Step2Fill = completedBrush;
                Step2Stroke = completedStroke;
                Step2TextColor = completedText;
                Step2LineColor = _currentViewIndex >= 2 ? completedLineColor : incompleteLineColor;
            }
            else
            {
                Step2Fill = incompleteBrush;
                Step2Stroke = incompleteStroke;
                Step2TextColor = incompleteText;
                Step2LineColor = incompleteLineColor;
            }

            // Step 3
            if (_currentViewIndex >= 2)
            {
                Step3Fill = completedBrush;
                Step3Stroke = completedStroke;
                Step3TextColor = completedText;
                Step3LineColor = _currentViewIndex >= 3 ? completedLineColor : incompleteLineColor;
            }
            else
            {
                Step3Fill = incompleteBrush;
                Step3Stroke = incompleteStroke;
                Step3TextColor = incompleteText;
                Step3LineColor = incompleteLineColor;
            }

            // Step 4
            if (_currentViewIndex >= 3)
            {
                Step4Fill = completedBrush;
                Step4Stroke = completedStroke;
                Step4TextColor = completedText;
            }
            else
            {
                Step4Fill = incompleteBrush;
                Step4Stroke = incompleteStroke;
                Step4TextColor = incompleteText;
            }
        }

        private bool CanGoNext()
        {
            return _currentViewIndex < _views.Count - 1;
        }

        private bool CanGoPrevious()
        {
            return _currentViewIndex > 0;
        }

        // Helper class to store view information
        private class ViewInfo
        {
            public string Name { get; }
            public object ViewModel { get; }

            public ViewInfo(string name, object viewModel)
            {
                Name = name;
                ViewModel = viewModel;
            }
        }
    }
}