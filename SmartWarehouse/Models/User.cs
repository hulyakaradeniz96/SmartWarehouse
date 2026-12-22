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
        public string Password { get; set; }
        public string Fullname { get; set; }

        //todo: bool CheckPassword(string input)
        //abstract bool CanDeleteProduct(), abstract bool CanManageSuppliers() 
    }
}
