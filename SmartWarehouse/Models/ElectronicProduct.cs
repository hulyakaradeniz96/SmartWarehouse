using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class ElectronicProduct:Product
    {
          public ElectronicProduct(string name, Category category, Supplier supplier, decimal purchasePrice, decimal salePrice, int stock, int criticalLevel, DateTime warrantyMonths) : base(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel)
        {
            WarrantyMonths = warrantyMonths;
        }

        public DateTime WarrantyMonths { get; set; }
    }
}
