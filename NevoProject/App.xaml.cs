using NevoProject.Models;
using NevoProject.Views;
namespace NevoProject
{
    public partial class App : Application
    {
        // The user who is currently signed in (null when nobody is signed in)
        public AppUser? CurrentUser { get; set; }
        // true - development and testing, false - production
        public bool IsDebugMode { get; set; } = true;

        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var navPage = new NavigationPage(new SignIn());
            return new Window(navPage);
            //return new Window(new AppShell());
        }
    }
}