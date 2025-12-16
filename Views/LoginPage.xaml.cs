using web2MAUIProject.ViewModels;

namespace web2MAUIProject.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
        BindingContext = new LoginViewModel();
    }
}