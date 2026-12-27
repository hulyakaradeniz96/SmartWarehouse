using SmartWarehouse.Exceptions;
using SmartWarehouse.Helpers;
using SmartWarehouse.Models;
using SmartWarehouse.Models.enums;
using SmartWarehouse.Repositories;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Services
{
    internal class InventoryService
    {
        private readonly Repository<Product> productList;
        private readonly Repository<Category> categoryList;
        private readonly Repository<Supplier> supplierList;
        private readonly Repository<StockMovement> stockMovementList;
        private readonly Dictionary<Category, List<Product>> categoriesWithProducts;

        public InventoryService(Repository<Product> products, Repository<Category> categories,
                                Repository<Supplier> suppliers, Repository<StockMovement> stockMovements)
        {
            productList = products;
            categoryList = categories;
            supplierList = suppliers;
            stockMovementList = stockMovements;
            categoriesWithProducts = new Dictionary<Category, List<Product>>();
        }
        #region Product

      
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
        //Category ve Supplier değişiminde diğer listeler etkileniyor=>ayrı funct. 
        public void UpdateProduct(Product product, string? name = null, decimal? purchasePrice = null,
                                decimal? salePrice = null, int? criticalLevel = null,
                                Category? newCategory = null, Supplier? newSupplier = null)
        {
            if (newCategory != null) ChangeCategory(product, newCategory);
            if (newSupplier != null) ChangeSupplier(product, newSupplier);

            if (name != null) product.Name = name;
            if (purchasePrice != null) product.PurchasePrice = purchasePrice.Value;
            if (salePrice != null) product.SalePrice = salePrice.Value;
            if (criticalLevel != null) product.CriticalLevel = criticalLevel.Value;
        }

        public void ChangeCategory(Product product, Category newCategory)
        {
            if (!categoriesWithProducts.ContainsKey(newCategory))
            {
                throw new KeyNotFoundException("Bu kategori kayıtlı değil.");
            }

            categoriesWithProducts[product.Category].Remove(product);
            categoriesWithProducts[newCategory].Add(product);
            product.Category = newCategory;
        }

        public void ChangeSupplier(Product product, Supplier newSupplier)
        {
            product.Supplier.ProductList.Remove(product);
            newSupplier.ProductList.Add(product);
            product.Supplier = newSupplier;
        }

        public IReadOnlyList<Product> GetProducts()
        {
            return productList.GetAll();
        }
        public Product? GetProductById(int id)
        {
            return productList.GetById(id);
        }
                #endregion
        #region Category and Supllier
        public void AddCategory(Category category)
        {
            categoryList.Add(category);
            categoriesWithProducts.Add(category, new List<Product>());
        }

        public void AddSupplier(Supplier supplier)
        {
            supplierList.Add(supplier);
        }
       
        public IReadOnlyList<Category> GetAllCategories()
        {//consoleda foreach ile gez.
            return categoryList.GetAll();
        }

        public IReadOnlyList<Supplier> GetAllSuppliers()
        {
            return supplierList.GetAll();
        }
        #endregion
        #region Stock
        // StockIn,StockOut,Sale
        public void StockIn(Product product, int quantity, User performedBy)
        {
            HelperMethods.CheckPositiveNumber(quantity);
            product.IncreaseStock(quantity);
            stockMovementList.Add(new StockMovement(product, quantity,DateTime.Now, performedBy, Types.StockIn));
        }
        public void StockOut(Product product, int quantity, User performedBy)
        {
            HelperMethods.CheckPositiveNumber(quantity);
            product.DecreaseStock(quantity);
            stockMovementList.Add(new StockMovement(product, quantity, DateTime.Now, performedBy, Types.StockOut));
        }

        public List<Product> Sell(Dictionary<Product, int> cart, User performedBy)
        {
            // önce hepsini kontrol et
            foreach (var item in cart)
            {
                HelperMethods.CheckPositiveNumber(item.Value);

                if (item.Key.Stock < item.Value)
                {
                    throw new InsufficientStockException(
                        $"{item.Key.Name} için stok yetersiz. Mevcut: {item.Key.Stock}, istenen: {item.Value}");
                }
            }

            // sorun yoksa stokları düş ve hareketleri kaydet
            foreach (var item in cart)
            {
                item.Key.DecreaseStock(item.Value);
                stockMovementList.Add(new StockMovement(item.Key, item.Value, DateTime.Now, performedBy, Types.Sale));
            }

            // satış sonrası kritik seviyedeki ürünler
            return cart.Keys.Where(p => p.IsCritical()).ToList();
        }





        #endregion


    }
}
