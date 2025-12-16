using System.Windows.Input;
using web2MAUIProject.Services;

namespace web2MAUIProject.ViewModels
{
    public class LoginViewModel
    {
        private readonly ApiService _api = new();

        public string Username { get; set; }
        public string Password { get; set; }

        public ICommand LoginCommand => new Command(async () =>
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter username and password", "OK");
                return;
            }
            var success = await _api.Login(Username, Password);

            if (success)
            {
                await Shell.Current.GoToAsync("//catalogue");
            }
            else
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Login Failed", "OK");
            }
        });
    }
}
