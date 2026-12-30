using SmartWarehouse.Models.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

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
        public List<Product> ProductList { get; } = new(); //o tedarikçinin sağladığı ürünler list.başta boş.inve

        public string GetReport()
        {
            //tedarikçinin bilgileri ve sağladığı ürün sayısı
            int productCount=ProductList.Count;
            return $"Tedarikçi Şirketin Adı: {CompanyName}, İletişimdeki Kişi: {ContactName},Telefon No: {Phone}, Mail: {Email}\n{productCount} adet ürün çeşidi sağlamaktadır.";
        }
    }
}
