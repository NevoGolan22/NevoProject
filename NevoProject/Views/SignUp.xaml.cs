using System.ComponentModel.DataAnnotations;
using System.Windows.Input;
using NevoProject.Helpers;
using NevoProject.ViewModels;

namespace NevoProject.Views;

public partial class SignUp : ContentPage
{
    public SignUp()
    {
        InitializeComponent();
        BindingContext = new SignUpViewModel(this.Navigation);
    }
}