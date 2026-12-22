using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class StandardProduct : Product
    {
        //todo: GetFinalPrice() metodunu override
        public StandardProduct(string name, Category category, Supplier supplier, decimal purchasePrice, decimal salePrice, int stock, int criticalLevel) : base(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel)
        {
        }
    }
}
