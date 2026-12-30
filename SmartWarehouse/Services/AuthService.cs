using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class AuthService
    {
        //giriş ve oturum
        private readonly Repository<User> _users;

        public User? CurrentUser { get; private set; }

        public AuthService(Repository<User> users)
        {
            _users = users;
        }
        public void AddUser(User user)
        {
            _users.Add(user);
        }
        public bool Login(string username, string password)
        {
            var user = _users.Find(u => u.Username == username).FirstOrDefault();

            if (user == null || !user.CheckPassword(password))
            {
                return false;
            }

            CurrentUser = user;
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }
    }
}
