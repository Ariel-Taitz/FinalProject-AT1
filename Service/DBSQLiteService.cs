using SignInWorkout.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SignInWorkout.Service
{
    public class DBSQLiteService : IDBService
    {
        // Add the Users property to match the interface
        public List<User> Users
        {
            get
            {
                // When you implement SQLite, this should return all users from the database
                // For now, return an empty list or throw NotImplementedException
                throw new NotImplementedException();
                // Or: return new List<User>();
            }
        }

        public void AddUser(User user)
        {
            throw new NotImplementedException();
        }

        public User GetUserByEmail(string uEmail)
        {
            throw new NotImplementedException();
        }

        public bool IsExist(string uEmail, string uPass)
        {
            throw new NotImplementedException();
        }

        public void RemoveUser(User user)
        {
            throw new NotImplementedException();
        }

        public void UpdateUser(User user)
        {
            throw new NotImplementedException();
        }
    }
}