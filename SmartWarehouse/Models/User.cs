using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    abstract class User : IEntity
    {
        public int Id { get; }
        private static int _id;
        protected User( string username, string password, string fullname)
        {
            Id = ++_id;
            Username = username;
            Password = password;
            Fullname = fullname;
        }

        public string Username { get; set; }
        public string Fullname { get; set; }


        private string _password;

        public string Password
        {
            set { _password = value; }
        }

        public bool CheckPassword(string pass)
        {
            if (_password == pass) return true;
            else return false;
        }


        public abstract bool CanDeleteProduct();
        public abstract bool CanManageSuppliers();
        public abstract bool CanManageCategories();




    }
}
