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

        //Yetkilendirme
        public override bool CanDeleteProduct()
        {
            return false;
        }

        public override bool CanManageCategories()
        {
            return false;
        }

        public override bool CanManageSuppliers()
        {
            return false;
        }
    }
}
