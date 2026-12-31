using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class PerishableProduct : Product
    {
        public PerishableProduct(string name, Category category, Supplier supplier, decimal purchasePrice, decimal salePrice, int stock, int criticalLevel, DateTime expirationDate) : base(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel)
        {
            ExpirationDate = expirationDate;
        }

        public DateTime ExpirationDate { get; set; }

        public override decimal GetFinalPrice()
        { //gelecek büyük. geçmiş küçük
            // Son kullanma tarihine 7 günden az kaldıysa (geçmişse de) %25 indirim
            if (ExpirationDate < DateTime.Today.AddDays(7))
                return 0.75m * SalePrice;
            else { return SalePrice; }
        }

        public override string GetReport()
        {
            return $"Bozulabilir Ürün Adı: {Name}, Kategorisi: {Category.Name},Tedarikçi: {Supplier.CompanyName}, Satış Fiyatı: {GetFinalPrice():C2} , Stok: {Stock}, Son Kullanma Tarihi: {ExpirationDate:dd.MM.yyyy}";
        }
    }
}
