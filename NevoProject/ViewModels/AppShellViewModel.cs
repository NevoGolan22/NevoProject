using CommunityToolkit.Mvvm.ComponentModel;
using NevoProject.Helpers;
using NevoProject.Views;
using System.Windows.Input;

namespace NevoProject.ViewModels
{
    public partial class AppShellViewModel : ObservableObject
    {
        [ObservableProperty]
        private string _homeIcon;
        [ObservableProperty]
        private string _accountIcon;
        [ObservableProperty]
        private string _adminIcon;
        [ObservableProperty]
        private string _exitIcon;

        // The admin button is shown only if the current user is an admin
        public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }

        public ICommand LogoutCommand { get; }
        public ICommand NavigateToAccountPageCommand { get; }
        public ICommand NavigateToAdminPageCommand { get; }
        public ICommand NavigateToHomePageCommand { get; }

        public AppShellViewModel()
        {
            HomeIcon = FontHelper.HOME_ICON;
            AccountIcon = FontHelper.ACCOUNT_ICON;
            AdminIcon = FontHelper.ADMIN_ICON;
            ExitIcon = FontHelper.LOGOUT_ICON;

            LogoutCommand = new Command(Logout);
            NavigateToAccountPageCommand = new Command(async () => { await Shell.Current.GoToAsync("AccountPage"); });
            NavigateToAdminPageCommand = new Command(async () => { await Shell.Current.GoToAsync("AdminPage"); });
            NavigateToHomePageCommand = new Command(async () => { await Shell.Current.GoToAsync("///MainPage"); });
        }

        private void Logout(object obj)
        {
            (App.Current as App)!.CurrentUser = null;
            OnPropertyChanged(nameof(IsAdmin));
            //Back to SignIn as the first page of the NavigationPage
            Application.Current!.Windows[0].Page = new NavigationPage(new SignIn());
        }
    }
}
