using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class SearchService
    {
        private readonly Repository<Product> productList;
        public SearchService(Repository<Product> products)
        {
            productList = products;
        }










    }
}
