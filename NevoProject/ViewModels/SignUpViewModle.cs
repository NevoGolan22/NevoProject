using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NevoProject.Helpers;
using NevoProject.Models;
using NevoProject.Services;
using System.Windows.Input;

namespace NevoProject.ViewModels
{
    public partial class SignUpViewModel : ObservableObject
    {
        private string? _firstName;
        private string? _lastName;
        private string? _email;
        private string? _password;
        private string? _mobile;
        private bool _entryAsPassword;
        private string? _passwordIconCode;
        private INavigation _navigation;
        private DBMokup? _db;

        public ICommand ShowPasswordCommand { get; }
        public ICommand SignUpCommand { get; }

        public SignUpViewModel(INavigation navigation)
        {
            _navigation = navigation;
            _db = new DBMokup();
            EntryAsPassword = true;
            PasswordIconCode = FontHelper.CLOSED_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePasswordButton);
            SignUpCommand = new Command(SignUp, Validate);

            if ((App.Current as App)?.IsDebugMode == true)
            {
                FirstName = "Amigo";
                LastName = "Cartel";
                UserEmail = "amigo.cartel@example.com";
                UserPassword = "123456";
                UserMobile = "0527766545";
            }
        }

        private void TogglePasswordButton()
        {
            PasswordIconCode = EntryAsPassword ? FontHelper.OPEN_EYE_ICON : FontHelper.CLOSED_EYE_ICON;
            EntryAsPassword = !EntryAsPassword;
        }

        private void SignUp()
        {
            var _user = new AppUser
            {
                FirstName = this.FirstName,
                LastName = this.LastName,
                UserEmail = this.UserEmail,
                UserPassword = this.UserPassword,
                UserMobile = this.UserMobile
            };
            //Insert the new user into the database
            _db!.Insert(_user);
            //Update the CurrentUser in the App class with the newly created user
            (App.Current as App)!.CurrentUser = _user;
            //Go to main page after successful registration
            Application.Current!.Windows[0].Page = new AppShell();
        }

        private bool Validate()
        {
            var fnameOK = !string.IsNullOrEmpty(FirstName);
            var lnameOK = !string.IsNullOrEmpty(LastName);
            var emailOK = !string.IsNullOrEmpty(UserEmail);
            var passOK = !string.IsNullOrEmpty(UserPassword) && UserPassword.Length > 5;
            var mobileOK = !string.IsNullOrEmpty(UserMobile) && UserMobile.Length == 10;

            return fnameOK && lnameOK && emailOK && passOK && mobileOK;
        }

        [RelayCommand]
        private async Task GoToSignIn()
        {
            // Navigate to the SignUp page
            await _navigation.PushAsync(new Views.SignIn());
        }

        public string? FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? UserEmail
        {
            get => _email;
            set
            {
                if (_email != value)
                {
                    _email = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? UserPassword
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(UserPassword));
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public string? UserMobile
        {
            get => _mobile;
            set
            {
                if (_mobile != value)
                {
                    _mobile = value;
                    OnPropertyChanged();
                    (SignUpCommand as Command)!.ChangeCanExecute();
                }
            }
        }

        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? PasswordIconCode
        {
            get => _passwordIconCode;
            set
            {
                if (_passwordIconCode != value)
                {
                    _passwordIconCode = value;
                    OnPropertyChanged();
                }
            }
        }
    }
}