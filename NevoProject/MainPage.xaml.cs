namespace NevoProject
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
            if (Application.Current?.Windows.Count > 0)
            {
                Application.Current.Windows[0].Page =
                    new NavigationPage(new Views.SignIn());
            }
        }
    }
}