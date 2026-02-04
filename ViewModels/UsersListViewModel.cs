using SignInWorkout.Models;
using SignInWorkout.Service;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

namespace SignInWorkout.ViewModels
{
    public class UsersListViewModel : ViewModelBase
    {
        #region Fields
        private string? _searchText;
        private List<User> _allUsers;
        private readonly IDBService _db;
        #endregion

        #region Properties
        public string? SearchText
        {
            get => _searchText;
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged();
                    ClearFilterCommand?.ChangeCanExecute();
                }
            }
        }

        public ObservableCollection<User> AllUsers { get; set; }
        #endregion

        #region Commands
        public Command? SearchCommand { get; }
        public Command? ClearFilterCommand { get; }
        public Command? DeleteUserCommand { get; }
        public Command? GetAllUsersCommand { get; }
        public Command? UserDetailsPage { get; }
        #endregion

        public UsersListViewModel(IDBService db)
        {
            _db = db;
            _allUsers = new List<User>();
            AllUsers = new ObservableCollection<User>();
            SearchCommand = new Command(OnSearch);
            DeleteUserCommand = new Command<User>(DeleteUser);
            UserDetailsPage = new Command<User>(GoToAccountPage);
            ClearFilterCommand = new Command(ClearFilter, () => !string.IsNullOrEmpty(SearchText));
            GetAllUsersCommand = new Command(LoadAllUsers);
        }

        private void LoadAllUsers()
        {
            _allUsers = _db.Users;
            AllUsers.Clear();
            foreach (var user in _allUsers)
            {
                AllUsers.Add(user);
            }
        }

        private void ClearFilter()
        {
            SearchText = string.Empty;
            GetAllUsersCommand?.Execute(null);
        }

        private void OnSearch()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                GetAllUsersCommand?.Execute(null);
                return;
            }

            var filteredUsers = _allUsers.Where(u =>
                u.FirstName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
                u.LastName?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true ||
                u.UserEmail?.Contains(SearchText, StringComparison.OrdinalIgnoreCase) == true
            ).ToList();

            AllUsers.Clear();
            foreach (var user in filteredUsers)
            {
                AllUsers.Add(user);
            }
        }

        private void DeleteUser(User user)
        {
            if (user != null)
            {
                AllUsers.Remove(user);
                _db.Users.Remove(user);
            }
        }

        private async void GoToAccountPage(User user)
        {
            if (user != null)
            {
                Dictionary<string, object> param = new Dictionary<string, object>
                {
                    { "selectedUser", user }  // no spaces!
                };
                await Shell.Current.GoToAsync("///UserDetailsPage", param);
            }
        }
    }
}