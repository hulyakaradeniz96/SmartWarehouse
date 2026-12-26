using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class StandardProduct : Product
    {
        public StandardProduct(string name, Category category, Supplier supplier, decimal purchasePrice, decimal salePrice, int stock, int criticalLevel) : base(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel)
        {
        }

        public override string GetReport()
        {
            return $"Ürün Adı: {Name}, Kategorisi: {Category.Name},Tedarikçi: {Supplier.CompanyName}, Satış Fiyatı: {GetFinalPrice():C2} , Stok: {Stock}";
        }
    }
}
