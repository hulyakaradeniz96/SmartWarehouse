using SmartWarehouse.Models.enums;
using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class StockMovement : IEntity
    {
        public StockMovement()
        {
            Id = ++_id;
        }
        private int _id;
        public int Id { get; }

        public Product Product { get; set; }
        public int Quantity { get; set; }
        public DateTime Date { get; set; }
        public User PerformedBy { get; set; }
        public Types Type { get; set; } //Sale,vs

    }
}
