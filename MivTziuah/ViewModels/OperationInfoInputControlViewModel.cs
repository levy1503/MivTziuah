using System;
using System.Collections.ObjectModel;

namespace MivTziuah.ViewModels
{
    public class OperationInfoInputControlViewModel : ViewModelBase
    {
        private string _operationName;
        private string _otherNames;
        private string _requestingUnit;
        private string _selectedClassification;
        private DateTime? _operationDate;

        public string OperationName
        {
            get => _operationName;
            set => SetProperty(ref _operationName, value);
        }

        public string OtherNames
        {
            get => _otherNames;
            set => SetProperty(ref _otherNames, value);
        }

        public string RequestingUnit
        {
            get => _requestingUnit;
            set => SetProperty(ref _requestingUnit, value);
        }

        public string SelectedClassification
        {
            get => _selectedClassification;
            set => SetProperty(ref _selectedClassification, value);
        }

        public DateTime? OperationDate
        {
            get => _operationDate;
            set => SetProperty(ref _operationDate, value);
        }

        public ObservableCollection<string> ClassificationTypes { get; }

        public OperationInfoInputControlViewModel()
        {
            // Initialize classification types
            ClassificationTypes = new ObservableCollection<string>
            {
                "סודי ביותר",    // Top Secret
                "סודי",          // Secret
                "מוגבל",         // Restricted
                "רגיל"           // Regular
            };

            // Set default date to today
            OperationDate = DateTime.Today;
        }
    }
}