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
    }
}
