namespace NevoProject
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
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