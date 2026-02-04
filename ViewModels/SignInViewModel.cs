using SignInWorkout.Helper;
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
    public class SignInViewModel : ViewModelBase
    {
        private Page _signUpPage;
        private IDBService _db;
        private string _userName;
        private string _password;
        private bool _entryAsPassword = true;
        private bool _signInMessageVisible = false;
        private string _loginMessage;
        private string _passIcon = FontHelper.OPEN_EYE_ICON;

        public INavigation Navigation { get; set; }
        public ICommand ShowPasswordCommand { get; }
        public ICommand SignInCommand { get; }
        public ICommand NavigateToSignUpCommand { get; }
        public SignInViewModel(SignUpPage signUpPage, IDBService dBService)
        {
            _signUpPage = signUpPage;
            _db = dBService;
            _entryAsPassword = true;
            _signInMessageVisible = false;
            ShowPasswordCommand = new Command(TogglePasswordButton);
            SignInCommand = new Command(SignInButtonClick);
            NavigateToSignUpCommand = new Command(async () => await Navigation.PushAsync(_signUpPage)); 
        }
        public bool EntryAsPassword
        {
            get { return _entryAsPassword; }
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignInButtonEnabled));
                }
            }
        }
        public string UserName
        {
            get { return _userName; }
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignInButtonEnabled));
                }
            }

        }
        public string UserPassword
        {
            get { return _password; }
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignInButtonEnabled));
                }
            }

        }
        public bool SignInMessageVisible
        {
            get { return _signInMessageVisible; }
            set
            {
                if (_signInMessageVisible != value)
                {
                    _signInMessageVisible = value;
                    OnPropertyChanged();
                }
            }
        }
        public string LoginMessage
        {
            get { return _loginMessage; }
            set
            {
                if (_loginMessage != value)
                {
                    _loginMessage = value;
                    OnPropertyChanged();
                }
            }
        }
        public bool IsSignInButtonEnabled
        {

            get => !(string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(UserPassword));

        }
        public string PassIcon
        {
            get { return _passIcon; }
            set
            {
                if (_passIcon != value)

                {
                    _passIcon = value;
                    OnPropertyChanged();
                }

            }
        }


        private void TogglePasswordButton()
        {
            EntryAsPassword = !EntryAsPassword;

            if (EntryAsPassword)
                PassIcon = FontHelper.CLOSED_EYE_ICON;
            else
                PassIcon = FontHelper.OPEN_EYE_ICON;
        }

        private void SignInButtonClick()
        {
            SignInMessageVisible = true;
            if (_db.IsExist(UserName, UserPassword))
            {
                //LoginMessage = "Welcome to My App!";
                //errorLbl.TextColor = Colors.Green;
                //Navigate to MainPage

                //Set Current User
                (App.Current as App)!.CurrentUser = _db.GetUserByEmail(UserName);

                //Navigate to Main Page of Shell
                var mainPage = IPlatformApplication.Current!.Services.GetService<AppShell>();
                Application.Current!.Windows[0].Page = mainPage;
            }
            else
            {
                LoginMessage = "User not exist!";
                //errorLbl.TextColor = Colors.Red;
            }
        }

    }
}
