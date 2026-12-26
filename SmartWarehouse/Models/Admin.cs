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


        //Yetkilendirme
        public override bool CanDeleteProduct()
        {
            return true;
        }

        public override bool CanManageCategories()
        {
            return true;
        }

        public override bool CanManageSuppliers()
        {
            return true;
        }
    }
}
