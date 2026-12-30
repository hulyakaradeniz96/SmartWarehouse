using SmartWarehouse.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.DTOs
{
    internal class TopSellingProduct
    {
        public Product Product { get; set; }
        public int TotalSold { get; set; }

    }
}
