using SmartWarehouse.Datas;
using SmartWarehouse.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse
{
    internal class ConsoleMenu
    {
        private readonly AuthService authService;
        private readonly InventoryService inventoryService;
        private readonly SearchService searchService;
        private readonly ReportService reportService;

        public ConsoleMenu(AuthService auth, InventoryService inventory, SearchService search, ReportService report)
        {
            authService = auth;
            inventoryService = inventory;
            searchService = search;
            reportService = report;
        }

        public void Setup()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("tr-TR");
            SeedData.Load(inventoryService, authService);
        }

    }
}
