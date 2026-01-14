namespace MivTziuah.ViewModels
{
    public class ExtraNotesInputControlViewModel : ViewModelBase
    {
        private string _message;

        public string Message
        {
            get => _message;
            set => SetProperty(ref _message, value);
        }

        public ExtraNotesInputControlViewModel()
        {
            Message = "Extra Notes";
        }
    }
}