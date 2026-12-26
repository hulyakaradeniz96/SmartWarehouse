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


        public override bool IsCritical()
        {
            if (CriticalLevel <= 10) return true;
            else return false;
        }



        public override string GetReport()
        {
            return $"Elektronik Ürün Adı: {Name}, Kategorisi: {Category.Name},Tedarikçi: {Supplier.CompanyName}, Satış Fiyatı: {GetFinalPrice():C2} , Stok: {Stock}, Son Garanti Tarihi: {WarrantyMonths:dd.MM.yyyy}";
        }
    }
}
