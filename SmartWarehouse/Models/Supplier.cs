using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Models
{
    internal class Supplier : IEntity, IReportable
    {
        private static int _id;

        public Supplier(string companyName, string contactName, string phone, string email)
        {
            Id = ++_id;
            CompanyName = companyName;
            ContactName = contactName;
            Phone = phone;
            Email = email;
        }

        public int Id { get; }

        public string CompanyName { get; set; }
        public string ContactName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }

        public string GetReport()
        {
            //tedarikçinin bilgileri ve sağladığı ürün sayısı

            throw new NotImplementedException();
        }
    }
}
