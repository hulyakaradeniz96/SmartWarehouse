using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class PerishableProduct:Product
    {
        public PerishableProduct(string name, Category category, Supplier supplier, decimal purchasePrice, decimal salePrice, int stock, int criticalLevel,DateTime expirationDate) : base(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel)
        {
            ExpirationDate = expirationDate;
        }
 
        public DateTime ExpirationDate { get; set; }

    }
}
