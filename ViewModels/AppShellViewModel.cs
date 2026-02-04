using SignInWorkout.Service;
using SignInWorkout.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace SignInWorkout.ViewModels
{
    public class AppShellViewModel : ViewModelBase
    {
        private Page _signInPage;

        public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }

        public ICommand GoToHomeCommand { get; }
        public ICommand GoToAccountCommand { get; }
        public ICommand GoToAdminCommand { get; }
        public ICommand LogoutCommand { get; }

        public AppShellViewModel(SignInPage signInPage)
        {
            _signInPage = signInPage;

            GoToHomeCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//MainPage");
            });

            GoToAccountCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//UserDetailsPage");
            });

            GoToAdminCommand = new Command(async () =>
            {
                await Shell.Current.GoToAsync("//AdminPage");
            });

            LogoutCommand = new Command(Logout);
        }

        private async void Logout(object obj)
        {
            (App.Current as App)!.CurrentUser = null;
            //OnPropertyChanged(nameof(IsAdmin));
            Application.Current.Windows[0].Page = _signInPage;
        }
    }
}