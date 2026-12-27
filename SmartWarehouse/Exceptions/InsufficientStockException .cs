using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Exceptions
{
    internal class InsufficientStockException : Exception
    {
        public InsufficientStockException(string message) : base(message)
        {
        }
    }
}
