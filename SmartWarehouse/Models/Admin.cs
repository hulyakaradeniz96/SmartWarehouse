using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class Admin : User
    {
        public Admin(string username, string password, string fullname) : base(username, password, fullname)
        {
        }
    }
}
