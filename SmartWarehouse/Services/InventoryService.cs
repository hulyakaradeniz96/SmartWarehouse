using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class InventoryService
    {
        Repository<Product> productList = new Repository<Product>();

        //stok ve satış işlerini yapar, kategori sözlüğünü güncel tutar. todo?categori dict. olşt
        //todo:Supplier'ın sağladığı ProductList'e de ürünü göndermemiz gerek
        public InventoryService() //ctorda repositories
        {
            var categoryList = new Repository<Category>();
            var supplierList = new Repository<Supplier>();
            var stockMovementList = new Repository<StockMovement>();
            Dictionary<Category,List<Product>> categoriesWithProducts=new Dictionary<Category, List<Product>>();
        }

        //PRODUCT Crud
        public void AddProduct(Product newProduct)
        {
           // productList
        }



















    }
}
