using NevoProject.Services;
using NevoProject.Helpers;
using NevoProject.ViewModels;
namespace NevoProject.Views;

public partial class SignIn : ContentPage
{
    public SignIn()
	{
		
		InitializeComponent();
		BindingContext = new SignInViewModel(this.Navigation);
	}   
}