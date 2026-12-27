using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class InventoryService
    {
        Repository<Product> productList;
        Repository<Category> categoryList;
        Repository<Supplier> supplierList;
        Repository<StockMovement> stockMovementList;
        Dictionary<Category, List<Product>> categoriesWithProducts;
        //stok ve satış işlerini yapar, kategori sözlüğünü güncel tutar. todo?categori dict. olşt
        //todo:Supplier'ın sağladığı ProductList'e de ürünü göndermemiz gerek
        public InventoryService() //ctorda repositories
        {
            productList = new Repository<Product>();
            categoryList = new Repository<Category>();
            supplierList = new Repository<Supplier>();
            stockMovementList = new Repository<StockMovement>();
            Dictionary<Category, List<Product>> categoriesWithProducts = new Dictionary<Category, List<Product>>();
        }

        //PRODUCT Crud
        public void AddProduct(Product newProduct)
        {

            if (categoriesWithProducts.ContainsKey(newProduct.Category))
            {
                categoriesWithProducts[newProduct.Category].Add(newProduct);
                productList.Add(newProduct);
                newProduct.Supplier.ProductList.Add(newProduct);
            }
            else
            {
                throw new KeyNotFoundException("Bu kategori kayıtlı değil.");
            }
        }

        public void RemoveProduct(Product deleteProduct)
        {
            categoriesWithProducts[deleteProduct.Category].Remove(deleteProduct);
            productList.Remove(deleteProduct.Id);
            deleteProduct.Supplier.ProductList.Remove(deleteProduct);
        }

        public void UpdateProduct(Product updProduct)
        {
//KEsin değil bak..
            Product oldProduct = productList.GetById(updProduct.Id);
            if(oldProduct.Category!= updProduct.Category)
            {
                categoriesWithProducts[oldProduct.Category].Remove(oldProduct);
                categoriesWithProducts[updProduct.Category].Add(updProduct);
            }
            if (oldProduct.Supplier != updProduct.Supplier) {

                oldProduct.Supplier.ProductList.Remove(oldProduct);
                updProduct.Supplier.ProductList.Add(updProduct);
            }
            oldProduct.Name=updProduct.Name;
            oldProduct.PurchasePrice = updProduct.PurchasePrice;
            oldProduct.SalePrice = updProduct.SalePrice;
            oldProduct.CriticalLevel = updProduct.CriticalLevel;

        }
















    }
}
