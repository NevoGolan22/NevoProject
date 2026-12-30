using NevoProject.ViewModels;

namespace NevoProject.Views
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnPage1Clicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//FirstPage");
        }

        private async void OnPage2Clicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//SecondPage");
        }

        private async void OnPage3Clicked(object? sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//ThirdPage");
        }

        private void OnSignOutClicked(object? sender, EventArgs e)
        {
            // Same logout as the button in the main menu
            (Shell.Current.BindingContext as AppShellViewModel)?.LogoutCommand.Execute(null);
        }
    }
}