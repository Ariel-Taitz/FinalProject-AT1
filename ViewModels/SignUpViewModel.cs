//using Android.Graphics;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using SignInWorkout.Helper;
using SignInWorkout.Models;
using SignInWorkout.Service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;


namespace SignInWorkout.ViewModels
{
    public class SignUpViewModel : ViewModelBase
    {
        private string? _firstName;
        private string? _lastName;
        private string? _userEmail;
        private string? _password;
        private string? _mobile;
        private bool _entryAsPassword;
        private string? _passwordIconCode;
        private readonly INavigation _navigation;
        private DBMockup _db;

        public string? FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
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
                }
            }
        }
        public string? UserEmail
        {
            get => _userEmail;
            set
            {
                if (_userEmail != value)
                {
                    _userEmail = value;
                    OnPropertyChanged();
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
                    OnPropertyChanged();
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

        public ICommand? ShowPasswordCommand { get; }
        public ICommand? SignUpCommand { get; }

        private void TogglePasswordButton_Clicked()
        {
            EntryAsPassword = !EntryAsPassword;
            PasswordIconCode = EntryAsPassword ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;
        }

        private async Task SignUpButton_Clicked()
        {
            if (!Validate())
            {
                await Toast.Make("Please try again", ToastDuration.Short, 14).Show();
                return;
            }

            _db.AddUser(new User
            {
                FirstName = FirstName!,
                LastName = LastName!,
                UserEmail = UserEmail!,
                UserPassword = UserPassword!,
                //UserMobile = UserMobile!
            });

            await Shell.Current.GoToAsync("//MainPage");
            //await Toast.Make("Hello " + FirstName, ToastDuration.Short, 14).Show();

            // Get navigation from the current page
            //var mainPage = IPlatformApplication.Current!.Services.GetService<AppShell>();
            //Application.Current!.Windows[0].Page = mainPage;
        }

        private bool Validate()
        {
            var fnameOK = !string.IsNullOrEmpty(FirstName);
            var lnameOK = !string.IsNullOrEmpty(LastName);
            var emailOK = !string.IsNullOrEmpty(UserEmail);
            var passOK = !string.IsNullOrEmpty(UserPassword) && UserPassword!.Length > 5;
            var mobileOK = !string.IsNullOrEmpty(UserMobile) && UserMobile!.Length == 10;
            return fnameOK && lnameOK && emailOK && passOK && mobileOK;
        }

        public SignUpViewModel()
        {
            _entryAsPassword = true;
            _passwordIconCode = FontHelper.CLOSED_EYE_ICON;
            ShowPasswordCommand = new Command(TogglePasswordButton_Clicked);
            SignUpCommand = new Command(async () => await SignUpButton_Clicked());
        }
    }
}
