using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    abstract class Product : IEntity,IReportable
    {
    
        private static int _id;

        protected Product(string name, Category category, Supplier supplier, decimal purchasePrice, decimal salePrice, int stock, int criticalLevel)
        {
            Id = ++_id;
            Name = name;
            Category = category;
            Supplier = supplier;
            PurchasePrice = purchasePrice;
            SalePrice = salePrice;
            Stock = stock;
            CriticalLevel = criticalLevel;
        }

        public int Id { get; }
        public string Name { get; set; }
        public Category Category { get; set; }
        public Supplier Supplier { get; set; }

        public decimal PurchasePrice { get; set; }
        public virtual decimal GetFinalPrice( )
        {
            return SalePrice;
        }

        public decimal SalePrice { get; set; }
        public int Stock { get; set; }
        public int CriticalLevel { get; set; }
        public abstract string GetReport();
        //todo:bool IsCritical (hesaplanan property)

    }
}
