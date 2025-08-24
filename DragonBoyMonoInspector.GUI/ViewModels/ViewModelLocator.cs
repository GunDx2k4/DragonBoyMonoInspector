namespace MonoInspector.GUI.ViewModels
{
    public class ViewModelLocator
    {
        private readonly MainWindowViewModel _mainWindowViewModel = new MainWindowViewModel();

        public MainWindowViewModel MainWindowViewModel => _mainWindowViewModel;
    }
}
