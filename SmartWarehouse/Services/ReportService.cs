using SmartWarehouse.DTOs;
using SmartWarehouse.Models;
using SmartWarehouse.Models.enums;
using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class ReportService
    {
        //raporlamalar
      

        private readonly InventoryService inventoryService;

        public ReportService(InventoryService inventory)
        {
            inventoryService = inventory;
        }

        public List<Product> GetCriticalProducts()
        {
           return inventoryService.GetAllProducts().Where(x => x.IsCritical).ToList();
        }

        public IReadOnlyDictionary<Category, List<Product>> GetProductsByCategory()
        {
            return inventoryService.GetAllCategoryDictionary();
        }
         public decimal GetTotalInventoryValue() //elimizdekilerin ederi
        {
            return inventoryService.GetAllProducts().Sum(x => x.PurchasePrice * x.Stock);
        }

        public List<TopSellingProduct> GetTopSellingProducts() 
            //satışlar=> ürünler => kim en çok satmış? 5. Key=>Product-group key
        {
            var groupProductSold = inventoryService.GetAllStockMovements().Where(x => x.Type == Types.Sale).GroupBy(x => x.Product).ToList();
            List<TopSellingProduct> topSelling = groupProductSold.Select(x => new TopSellingProduct
            {
                Product = x.Key,
                TotalSold = x.Sum(y => y.Quantity)
            }).OrderByDescending(x => x.TotalSold).Take(5).ToList();
            return topSelling;
        }

        public List<PerishableProduct> GetExpiringProducts()
        {
            return inventoryService.GetAllProducts().OfType<PerishableProduct>().Where(x=>x.ExpirationDate>=DateTime.Today && x.ExpirationDate < DateTime.Today.AddDays(7)).OrderBy(x=>x.ExpirationDate).ToList();
        }

        public List<IReportable> GetAllReportables()
        {
            var report= new List<IReportable>();
            report.AddRange(inventoryService.GetAllProducts());
            report.AddRange(inventoryService.GetAllSuppliers());
            return report;
        }

    }
}
