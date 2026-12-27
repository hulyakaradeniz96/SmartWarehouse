using SmartWarehouse.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.DTOs
{
    internal class CartItem
    {
        public CartItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
        }

        public Product Product { get; set; }
        public int Quantity { get; set; }
        public decimal CartSubTotal => Product.GetFinalPrice() * Quantity;

    }
}
