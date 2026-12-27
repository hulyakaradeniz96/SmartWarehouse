using SmartWarehouse.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.DTOs
{
    internal class SaleSummary
    {
        public decimal SubTotal { get; set; }
        public decimal Kdv { get; set; }
        public decimal GrandTotal { get; set; }
        public List<Product> CriticalProducts { get; set; } = new();
    }
}
