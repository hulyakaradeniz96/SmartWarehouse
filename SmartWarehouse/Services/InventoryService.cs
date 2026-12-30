using SmartWarehouse.DTOs;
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
        const decimal kdvRate = 0.20m;
      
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

        public IReadOnlyList<Product> GetAllProducts()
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
        public void AddToCart(List<CartItem> cart, Product product, int quantity)
        {
            HelperMethods.CheckPositiveNumber(quantity);

            var existing = cart.FirstOrDefault(x => x.Product.Id == product.Id);//eklenmiş ürünse miktar artmslı
            int inCart = existing?.Quantity ?? 0;   // sepette yoksa 0

            if (product.Stock - inCart < quantity)
            {
                throw new InsufficientStockException(
                    $"{product.Name} için stok yetersiz. Mevcut: {product.Stock}, sepette: {inCart}, istenen: {quantity}");
            }

            if (existing != null)
            {
                existing.Quantity += quantity;
            }
            else
            {
                cart.Add(new CartItem(product, quantity));
            }
        }
        public SaleSummary Sell(List<CartItem> cart, User performedBy)
        {
            CheckStockSufficiency(cart);
            PerformStockDecrease(cart, performedBy);

            var summary = CalculateTotals(cart);
            summary.CriticalProducts = ReturnCriticalLevelProducts(cart);
            return summary;
        }
        public SaleSummary CalculateTotals(List<CartItem> cart)
        {
            decimal subTotal = cart.Sum(x => x.CartSubTotal);
            decimal kdv = subTotal * kdvRate;

            return new SaleSummary
            {
                SubTotal = subTotal,
                Kdv = kdv,
                GrandTotal = subTotal + kdv
            };
        }
        private void CheckStockSufficiency(List<CartItem> cart)
        {
            foreach (var item in cart)
            {
                HelperMethods.CheckPositiveNumber(item.Quantity);

                if (item.Product.Stock < item.Quantity)
                {
                    throw new InsufficientStockException(
                        $"{item.Product.Name} için stok yetersiz. Mevcut: {item.Product.Stock}, istenen: {item.Quantity}");
                }
            }
        }

        private void PerformStockDecrease(List<CartItem> cart, User performedBy)
        {
            foreach (var item in cart)
            {
                item.Product.DecreaseStock(item.Quantity);
                stockMovementList.Add(new StockMovement(item.Product, item.Quantity, DateTime.Now, performedBy, Types.Sale));
            }
        }

        private List<Product> ReturnCriticalLevelProducts(List<CartItem> cart)
        {
            return cart.Select(x => x.Product).Where(p => p.IsCritical).ToList();
        }

        public IReadOnlyList<StockMovement> GetAllStockMovements()
        {
            return stockMovementList.GetAll();
        }

        #endregion

        public IReadOnlyDictionary<Category, List<Product>> GetAllCategoryDictionary()
        {
            return categoriesWithProducts.AsReadOnly();
        }



    }
}
