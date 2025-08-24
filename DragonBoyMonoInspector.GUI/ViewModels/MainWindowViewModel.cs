using ControlzEx.Theming;
using MonoInspector.GUI.Core;
using MonoInspector.GUI.Models;
using MahApps.Metro.Controls.Dialogs;
using System.Diagnostics;
using System.Windows.Input;

namespace MonoInspector.GUI.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        private string _themeIconKind = "MoonFill";
        public string ThemeIconKind
        {
            get => _themeIconKind;
            set => SetProperty(ref _themeIconKind, value);
        }

        public string Title => $"{Constants.ApplicationName} [{Constants.Version}]";

        public List<Server> Servers => Server.LoadServers();

        private Server _selectedServer;

        public Server SelectedServer
        {
            get => _selectedServer;
            set => SetProperty(ref _selectedServer, value);
        }

        private Account _selectedAccount = new Account();
        public Account SelectedAccount
        {
            get => _selectedAccount;
            set => SetProperty(ref _selectedAccount, value);
        }

        public ICommand ThemeCommand { get; }
        public ICommand LoginCommand { get; }

        public MainWindowViewModel()
        {
            _selectedServer = Servers[0] ?? new Server(-1,0,"null","0",0);
            ThemeCommand = new RelayCommand(ToggleTheme);
            LoginCommand = new RelayCommand(Login);
        }

        private void ToggleTheme()
        {
            var currentTheme = ThemeManager.Current.DetectTheme();
            if (currentTheme != null)
            {
                string newBaseColor = currentTheme.BaseColorScheme == Constants.ThemeLight ? Constants.ThemeDark : Constants.ThemeLight;
                ThemeManager.Current.ChangeThemeBaseColor(System.Windows.Application.Current, newBaseColor);

                ThemeIconKind = newBaseColor == Constants.ThemeLight ? "MoonFill" : "SunFill";
            }
        }

        private async void Login()
        {
            if (SelectedServer == null)
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, "Error", "Please select a server.");
                return;
            }
            if (string.IsNullOrEmpty(SelectedAccount.Username) || string.IsNullOrEmpty(SelectedAccount.Password))
            {
                await DialogCoordinator.Instance.ShowMessageAsync(this, "Error", "Please enter your username and password.");
                return;
            }

            Process proc = Process.Start(Properties.Resources.PathGame);
        }
    }
}
