using SmartWarehouse.Models;
using SmartWarehouse.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Datas
{
    internal static class SeedData
    {
        public static void Load(InventoryService inventory, AuthService auth)
        {
            // Kullanıcılar
            auth.AddUser(new Admin("admin", "1234", "Ayşe Yılmaz"));
            auth.AddUser(new Staff("personel", "1234", "Mehmet Demir"));

            // Kategoriler
            var elektronik = new Category("Elektronik", "Elektronik ürünler ve aksesuarlar");
            var gida = new Category("Gıda", "Yiyecek ve içecek");
            var kirtasiye = new Category("Kırtasiye", "Ofis ve okul malzemeleri");
            var temizlik = new Category("Temizlik", "Temizlik ürünleri");

            inventory.AddCategory(elektronik);
            inventory.AddCategory(gida);
            inventory.AddCategory(kirtasiye);
            inventory.AddCategory(temizlik);

            // Tedarikçiler
            var tekno = new Supplier("Tekno Dağıtım", "Ali Kaya", "0212 000 00 01", "ali@tekno.example");
            var anadolu = new Supplier("Anadolu Gıda", "Zeynep Ak", "0212 000 00 02", "zeynep@anadolu.example");
            var genel = new Supplier("Genel Toptan", "Murat Şen", "0212 000 00 03", "murat@genel.example");

            inventory.AddSupplier(tekno);
            inventory.AddSupplier(anadolu);
            inventory.AddSupplier(genel);

            // Ürünler: ad, kategori, tedarikçi, alış, satış, stok, kritik seviye, (özel alan)
            inventory.AddProduct(new ElectronicProduct("USB-C Kablo", elektronik, tekno, 60m, 120m, 2, 8, 24));       // kritik
            inventory.AddProduct(new ElectronicProduct("Kablosuz Mouse", elektronik, tekno, 250m, 400m, 25, 5, 24));
            inventory.AddProduct(new ElectronicProduct("Klavye", elektronik, tekno, 400m, 650m, 15, 5, 24));
            inventory.AddProduct(new ElectronicProduct("Kulaklık", elektronik, tekno, 700m, 1100m, 10, 3, 12));

            inventory.AddProduct(new PerishableProduct("Süt 1L", gida, anadolu, 25m, 35m, 40, 10, DateTime.Today.AddDays(3)));      // indirimli
            inventory.AddProduct(new PerishableProduct("Yoğurt 1kg", gida, anadolu, 45m, 65m, 18, 10, DateTime.Today.AddDays(5)));  // indirimli
            inventory.AddProduct(new PerishableProduct("Peynir 500g", gida, anadolu, 90m, 130m, 20, 5, DateTime.Today.AddDays(60)));
            inventory.AddProduct(new PerishableProduct("Makarna 500g", gida, anadolu, 15m, 25m, 100, 20, DateTime.Today.AddDays(400)));

            inventory.AddProduct(new StandardProduct("A4 Fotokopi Kağıdı", kirtasiye, genel, 80m, 110m, 3, 10));      // kritik
            inventory.AddProduct(new StandardProduct("Tükenmez Kalem", kirtasiye, genel, 8m, 15m, 200, 50));
            inventory.AddProduct(new StandardProduct("Defter", kirtasiye, genel, 30m, 50m, 60, 20));
            inventory.AddProduct(new StandardProduct("Zımba", kirtasiye, genel, 70m, 110m, 12, 5));

            inventory.AddProduct(new StandardProduct("Bulaşık Deterjanı", temizlik, genel, 55m, 85m, 5, 15));         // kritik
            inventory.AddProduct(new StandardProduct("Yüzey Temizleyici", temizlik, genel, 40m, 65m, 30, 10));
            inventory.AddProduct(new StandardProduct("Sıvı Sabun", temizlik, genel, 35m, 55m, 25, 10));
        }
    }
}
