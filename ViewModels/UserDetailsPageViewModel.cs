using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using SignInWorkout.Models;
using SignInWorkout.Service;

namespace SignInWorkout.ViewModels
{
    public class UserDetailsPageViewModel : ViewModelBase, IQueryAttributable
    {
        #region Fields
        private readonly IDBService _db;
        private User? _selectedUser;
        private string? _firstName;
        private string? _lastName;
        private string? _email;
        private string? _mobile;
        #endregion

        #region Properties
        public string? FirstName
        {
            get => _firstName;
            set { _firstName = value; OnPropertyChanged(); }
        }

        public string? LastName
        {
            get => _lastName;
            set { _lastName = value; OnPropertyChanged(); }
        }

        public string? Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public string? Mobile
        {
            get => _mobile;
            set { _mobile = value; OnPropertyChanged(); }
        }
        #endregion

        #region Commands
        public Command UpdateCommand { get; }
        public Command DeleteCommand { get; }
        #endregion

        public UserDetailsPageViewModel(IDBService db)
        {
            _db = db;
            UpdateCommand = new Command(OnUpdate);
            DeleteCommand = new Command(OnDelete);
        }

        // Shell calls this automatically when navigating with parameters
        public void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("selectedUser", out var obj) && obj is User user)
            {
                _selectedUser = user;
                FirstName = user.FirstName;
                LastName = user.LastName;
                Email = user.UserEmail;
                //Mobile  = user.Phone;
            }
        }

        private void OnUpdate()
        {
            if (_selectedUser == null) return;

            _selectedUser.FirstName = FirstName;
            _selectedUser.LastName = LastName;
            //selectedUser.Phone   = Mobile;

            Application.Current!.MainPage!.DisplayAlert(
                "Success", "User updated successfully.", "OK");

            Shell.Current.GoToAsync("..");
        }

        private async void OnDelete()
        {
            if (_selectedUser == null) return;

            bool confirmed = await Application.Current!.MainPage!.DisplayAlert(
                "Delete User",
                $"Are you sure you want to delete {_selectedUser.FirstName} {_selectedUser.LastName}?",
                "Yes", "No");

            if (!confirmed) return;

            _db.Users.Remove(_selectedUser);

            await Application.Current!.MainPage!.DisplayAlert(
                "Success", "User deleted successfully.", "OK");

            await Shell.Current.GoToAsync("..");
        }
    }
}