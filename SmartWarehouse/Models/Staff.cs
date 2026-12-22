using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class Staff : User
    {
        public Staff(string username, string password, string fullname) : base(username, password, fullname)
        {
        }
    }
}
