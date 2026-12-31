using SmartWarehouse.Datas;
using SmartWarehouse.DTOs;
using SmartWarehouse.Exceptions;
using SmartWarehouse.Helpers;
using SmartWarehouse.Models;
using SmartWarehouse.Repositories;
using SmartWarehouse.Services;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Text;

namespace SmartWarehouse
{
    internal class ConsoleMenu
    {
        private readonly AuthService authService;
        private readonly InventoryService inventoryService;
        private readonly SearchService searchService;
        private readonly ReportService reportService;

        public ConsoleMenu()
        {
            var products = new Repository<Product>();
            var categories = new Repository<Category>();
            var suppliers = new Repository<Supplier>();
            var movements = new Repository<StockMovement>();

            authService = new AuthService(new Repository<User>());
            inventoryService = new InventoryService(products, categories, suppliers, movements);
            searchService = new SearchService(products);
            reportService = new ReportService(inventoryService);
        }
        #region Başlangıç ve Giriş
        private void Setup()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo("tr-TR");
            SeedData.Load(inventoryService, authService);
        }

        public void Run()
        {
            Setup();
            bool running = true;
            while (running)
            {
                if (!GetLoginInfo())
                {
                    Console.WriteLine("3 hatalı deneme yaptınız. Program 2 dakika sonra çalışmaya devam edecektir.");
                    Thread.Sleep(TimeSpan.FromMinutes(2));
                    Console.WriteLine("Kilit açıldı, hatalı deneme hakkınız yenilendi.");
                    continue; // GetLoginInfo her çağrıldığında 3 hakla baştan başlar
                }
                running = MainMenu(); //oturum kapatılırsa true => tekrar giriş ekranı
            }
            Console.WriteLine("Program kapatıldı.");
        }

        private bool GetLoginInfo()
        {
            int kalanHak = 3;

            while (kalanHak > 0)
            {
                PrintTitle("AKILLI DEPO SİSTEMİ");
                string username = HelperMethods.ReadString("Kullanıcı adı: ");
                string password = HelperMethods.ReadString("Şifre: ");

                if (authService.Login(username, password))
                {
                    string role = authService.CurrentUser is Admin ? "Yönetici" : "Personel";
                    Console.WriteLine($"Hoş geldiniz, {authService.CurrentUser!.Fullname} ({role})");
                    return true;
                }

                kalanHak--;
                Console.WriteLine($"Kullanıcı adı veya şifre hatalı. Kalan hak: {kalanHak}");
            }

            return false;
        }
#endregion

        #region Ana Menü
        private bool MainMenu()
        {
            while (true)
            {
                PrintTitle("ANA MENÜ");
                Console.WriteLine("1) Ürün İşlemleri");
                Console.WriteLine("2) Kategori / Tedarikçi İşlemleri");
                Console.WriteLine("3) Arama ve Filtreleme");
                Console.WriteLine("4) Stok Hareketleri");
                Console.WriteLine("5) Satış Yap");
                Console.WriteLine("6) Raporlar");
                Console.WriteLine("7) Oturumu Kapat");
                Console.WriteLine("0) Çıkış");

                int choice = HelperMethods.ReadInt("Seçiminiz: ", 0, 7);

                try
                {
                    switch (choice)
                    {
                        case 1: ProductMenu(); break;
                        case 2: CategorySupplierMenu(); break;
                        case 3: SearchMenu(); break;
                        case 4: StockMenu(); break;
                        case 5: SaleMenu(); break;
                        case 6: ReportMenu(); break;
                        case 7:
                            authService.Logout();
                            Console.WriteLine("Oturum kapatıldı.");
                            return true;
                        case 0:
                            return false;
                    }
                }
                catch (Exception ex) //beklenmeyen hatada program çökmesin
                {
                    Console.WriteLine($"Hata: {ex.Message}");
                }
            }
        }
        #endregion

        #region Ürün İşlemleri
        private void ProductMenu()
        {
            while (true)
            {
                PrintTitle("ÜRÜN İŞLEMLERİ");
                Console.WriteLine("1) Ürünleri Listele");
                Console.WriteLine("2) Ürün Ekle");
                Console.WriteLine("3) Ürün Güncelle");
                Console.WriteLine("4) Ürün Sil");
                Console.WriteLine("0) Geri");

                switch (HelperMethods.ReadInt("Seçiminiz: ", 0, 4))
                {
                    case 1: PrintProductTable(inventoryService.GetAllProducts()); break;
                    case 2: AddProduct(); break;
                    case 3: UpdateProduct(); break;
                    case 4: RemoveProduct(); break;
                    case 0: return;
                }
            }
        }

        private void AddProduct()
        {
            Console.WriteLine("1) Standart  2) Elektronik  3) Bozulabilir  0) Vazgeç");
            int type = HelperMethods.ReadInt("Ürün türü: ", 0, 3);
            if (type == 0) return;

            Category? category = SelectCategory();
            if (category == null) return;

            Supplier? supplier = SelectSupplier();
            if (supplier == null) return;

            string name = ReadRequiredString("Ürün adı: ");
            decimal purchasePrice = HelperMethods.ReadDecimal("Alış fiyatı: ");
            decimal salePrice = HelperMethods.ReadDecimal("Satış fiyatı: ");
            int stock = HelperMethods.ReadInt("Stok: ", 0, int.MaxValue);
            int criticalLevel = HelperMethods.ReadInt("Kritik seviye: ", 0, int.MaxValue);

            Product newProduct;
            switch (type)
            {
                case 2:
                    int warrantyMonths = HelperMethods.ReadInt("Garanti süresi (ay): ", 0, 120);
                    newProduct = new ElectronicProduct(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel, warrantyMonths);
                    break;
                case 3:
                    DateTime expirationDate = ReadDate("Son kullanma tarihi (gg.aa.yyyy): ");
                    newProduct = new PerishableProduct(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel, expirationDate);
                    break;
                default:
                    newProduct = new StandardProduct(name, category, supplier, purchasePrice, salePrice, stock, criticalLevel);
                    break;
            }

            inventoryService.AddProduct(newProduct);
            Console.WriteLine($"{newProduct.Name} eklendi. Id: {newProduct.Id}");
        }

        private void UpdateProduct()
        {
            Product? product = SelectProduct();
            if (product == null) return;

            Console.WriteLine("1) Ad  2) Alış fiyatı  3) Satış fiyatı  4) Kritik seviye  5) Kategori  6) Tedarikçi  0) Vazgeç");
            switch (HelperMethods.ReadInt("Neyi değiştirmek istiyorsunuz: ", 0, 6))
            {
                case 1:
                    inventoryService.UpdateProduct(product, name: ReadRequiredString("Yeni ad: "));
                    break;
                case 2:
                    inventoryService.UpdateProduct(product, purchasePrice: HelperMethods.ReadDecimal("Yeni alış fiyatı: "));
                    break;
                case 3:
                    inventoryService.UpdateProduct(product, salePrice: HelperMethods.ReadDecimal("Yeni satış fiyatı: "));
                    break;
                case 4:
                    inventoryService.UpdateProduct(product, criticalLevel: HelperMethods.ReadInt("Yeni kritik seviye: ", 0, int.MaxValue));
                    break;
                case 5:
                    Category? newCategory = SelectCategory();
                    if (newCategory == null) return;
                    inventoryService.UpdateProduct(product, newCategory: newCategory);
                    break;
                case 6:
                    Supplier? newSupplier = SelectSupplier();
                    if (newSupplier == null) return;
                    inventoryService.UpdateProduct(product, newSupplier: newSupplier);
                    break;
                case 0:
                    return;
            }
            Console.WriteLine("Ürün güncellendi.");
        }

        private void RemoveProduct()
        {
            if (!CheckPermission(authService.CurrentUser!.CanDeleteProduct())) return;

            Product? product = SelectProduct();
            if (product == null) return;

            if (Confirm($"{product.Name} silinsin mi?"))
            {
                inventoryService.RemoveProduct(product);
                Console.WriteLine("Ürün silindi.");
            }
        }
        #endregion

        #region Kategori ve Tedarikçi
        private void CategorySupplierMenu()
        {
            while (true)
            {
                PrintTitle("KATEGORİ / TEDARİKÇİ İŞLEMLERİ");
                Console.WriteLine("1) Kategorileri Listele");
                Console.WriteLine("2) Kategori Ekle");
                Console.WriteLine("3) Tedarikçileri Listele");
                Console.WriteLine("4) Tedarikçi Ekle");
                Console.WriteLine("5) Tedarikçinin Ürünlerini Listele");
                Console.WriteLine("0) Geri");

                switch (HelperMethods.ReadInt("Seçiminiz: ", 0, 5))
                {
                    case 1: PrintCategories(); break;
                    case 2: AddCategory(); break;
                    case 3: PrintSuppliers(); break;
                    case 4: AddSupplier(); break;
                    case 5:
                        Supplier? supplier = SelectSupplier();
                        if (supplier != null) PrintProductTable(supplier.ProductList);
                        break;
                    case 0: return;
                }
            }
        }

        private void AddCategory()
        {
            if (!CheckPermission(authService.CurrentUser!.CanManageSuppliers())) return;

            string name = ReadRequiredString("Kategori adı: ");
            string description = ReadRequiredString("Açıklama: ");
            inventoryService.AddCategory(new Category(name, description));
            Console.WriteLine("Kategori eklendi.");
        }

        private void AddSupplier()
        {
            if (!CheckPermission(authService.CurrentUser!.CanManageSuppliers())) return;

            string companyName = ReadRequiredString("Şirket adı: ");
            string contactName = ReadRequiredString("Yetkili kişi: ");
            string phone = ReadRequiredString("Telefon: ");
            string email = ReadRequiredString("E-posta: ");
            inventoryService.AddSupplier(new Supplier(companyName, contactName, phone, email));
            Console.WriteLine("Tedarikçi eklendi.");
        }
        #endregion

        #region Arama ve Filtreleme
        private void SearchMenu()
        {
            while (true)
            {
                PrintTitle("ARAMA VE FİLTRELEME");
                Console.WriteLine("1) Ada Göre Ara (doğrusal arama)");
                Console.WriteLine("2) Ada Göre Ara (LINQ)");
                Console.WriteLine("3) Id'ye Göre Ara (ikili arama)");
                Console.WriteLine("4) Id'ye Göre Ara (LINQ)");
                Console.WriteLine("5) Kategoriye Göre Filtrele");
                Console.WriteLine("6) Fiyat Aralığına Göre Filtrele");
                Console.WriteLine("0) Geri");

                switch (HelperMethods.ReadInt("Seçiminiz: ", 0, 6))
                {
                    case 1:
                        PrintProductTable(searchService.SearchAsText(ReadRequiredString("Ürün adı: ")));
                        break;
                    case 2:
                        PrintProductTable(searchService.SearchTextByLinq(ReadRequiredString("Ürün adı: ")));
                        break;
                    case 3:
                        PrintSingleProduct(searchService.SearchIdByDoubleSystem(HelperMethods.ReadInt("Ürün Id: ", 1, int.MaxValue)));
                        break;
                    case 4:
                        PrintSingleProduct(searchService.SearchIdByLinq(HelperMethods.ReadInt("Ürün Id: ", 1, int.MaxValue)));
                        break;
                    case 5:
                        Category? category = SelectCategory();
                        if (category != null) PrintProductTable(searchService.SearchCategoryId(category.Id));
                        break;
                    case 6:
                        decimal min = HelperMethods.ReadDecimal("En düşük fiyat: ");
                        decimal max = HelperMethods.ReadDecimal("En yüksek fiyat: ");
                        if (min > max)
                        {
                            Console.WriteLine("En düşük fiyat, en yüksek fiyattan büyük olamaz.");
                            break;
                        }
                        PrintProductTable(searchService.SearchSalePrice(min, max));
                        break;
                    case 0: return;
                }
            }
        }
        #endregion

        #region Stok Hareketleri
        private void StockMenu()
        {
            while (true)
            {
                PrintTitle("STOK HAREKETLERİ");
                Console.WriteLine("1) Stok Girişi");
                Console.WriteLine("2) Stok Çıkışı (fire, iade vb.)");
                Console.WriteLine("3) Hareket Geçmişi");
                Console.WriteLine("0) Geri");

                switch (HelperMethods.ReadInt("Seçiminiz: ", 0, 3))
                {
                    case 1: StockIn(); break;
                    case 2: StockOut(); break;
                    case 3: PrintStockMovements(); break;
                    case 0: return;
                }
            }
        }

        private void StockIn()
        {
            Product? product = SelectProduct();
            if (product == null) return;

            //stok + miktar int sınırını aşmasın
            int quantity = HelperMethods.ReadInt("Giriş miktarı: ", 1, 100000);
            inventoryService.StockIn(product, quantity, authService.CurrentUser!);
            Console.WriteLine($"Stok girişi yapıldı. Yeni stok: {product.Stock}");
        }

        private void StockOut()
        {
            Product? product = SelectProduct();
            if (product == null) return;

            int quantity = HelperMethods.ReadInt("Çıkış miktarı: ", 1, int.MaxValue);
            try
            {
                inventoryService.StockOut(product, quantity, authService.CurrentUser!);
                Console.WriteLine($"Stok çıkışı yapıldı. Yeni stok: {product.Stock}");
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void PrintStockMovements()
        {
            PrintTitle("STOK HAREKET GEÇMİŞİ");
            var movements = inventoryService.GetAllStockMovements();
            if (movements.Count == 0)
            {
                Console.WriteLine("Henüz stok hareketi yok.");
                return;
            }

            Console.WriteLine($"{"Id",-5}{"Tarih",-18}{"Ürün",-22}{"Tür",-10}{"Miktar",8}  Kullanıcı");
            PrintLine();
            foreach (var item in movements)
            {
                Console.WriteLine($"{item.Id,-5}{item.Date,-18:dd.MM.yyyy HH:mm}{Shorten(item.Product.Name, 20),-22}{item.Type,-10}{item.Quantity,8}  {item.PerformedBy.Fullname}");
            }
        }
        #endregion

        #region Satış
        private void SaleMenu()
        {
            var cart = new List<CartItem>();

            while (true)
            {
                PrintTitle("SATIŞ");
                Console.WriteLine("1) Sepete Ürün Ekle");
                Console.WriteLine("2) Sepeti Göster");
                Console.WriteLine("3) Satışı Tamamla");
                Console.WriteLine("0) Satışı İptal Et");

                switch (HelperMethods.ReadInt("Seçiminiz: ", 0, 3))
                {
                    case 1:
                        AddToCart(cart);
                        break;
                    case 2:
                        PrintCart(cart, inventoryService.CalculateTotals(cart));
                        break;
                    case 3:
                        if (CompleteSale(cart)) return;
                        break;
                    case 0:
                        Console.WriteLine("Satış iptal edildi, stoklar değişmedi.");
                        return;
                }
            }
        }

        private void AddToCart(List<CartItem> cart)
        {
            PrintProductTable(inventoryService.GetAllProducts());
            Product? product = SelectProduct();
            if (product == null) return;

            int quantity = HelperMethods.ReadInt("Adet: ", 1, int.MaxValue);
            try
            {
                inventoryService.AddToCart(cart, product, quantity);
                Console.WriteLine($"{quantity} adet {product.Name} sepete eklendi.");
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private bool CompleteSale(List<CartItem> cart)
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Sepet boş.");
                return false;
            }

            PrintCart(cart, inventoryService.CalculateTotals(cart));
            if (!Confirm("Satışı onaylıyor musunuz?")) return false;

            try
            {
                SaleSummary summary = inventoryService.Sell(cart, authService.CurrentUser!);

                PrintTitle("SATIŞ FİŞİ");
                Console.WriteLine($"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}");
                Console.WriteLine($"Satışı yapan: {authService.CurrentUser!.Fullname}");
                PrintCart(cart, summary);

                if (summary.CriticalProducts.Count > 0)
                {
                    Console.WriteLine("DİKKAT! Kritik seviyeye düşen ürünler:");
                    PrintProductTable(summary.CriticalProducts);
                }
                return true;
            }
            catch (InsufficientStockException ex)
            {
                Console.WriteLine(ex.Message);
                return false;
            }
        }

        private void PrintCart(List<CartItem> cart, SaleSummary summary)
        {
            if (cart.Count == 0)
            {
                Console.WriteLine("Sepet boş.");
                return;
            }

            Console.WriteLine($"{"Ürün",-22}{"Adet",6}{"Birim Fiyat",16}{"Tutar",18}");
            PrintLine();
            foreach (var item in cart)
            {
                Console.WriteLine($"{Shorten(item.Product.Name, 20),-22}{item.Quantity,6}{item.Product.GetFinalPrice(),16:C2}{item.CartSubTotal,18:C2}");
            }
            PrintLine();
            Console.WriteLine($"{"Ara Toplam:",-15}{summary.SubTotal,18:C2}");
            Console.WriteLine($"{"KDV:",-15}{summary.Kdv,18:C2}");
            Console.WriteLine($"{"Genel Toplam:",-15}{summary.GrandTotal,18:C2}");
        }
        #endregion

        #region Raporlar
        private void ReportMenu()
        {
            while (true)
            {
                PrintTitle("RAPORLAR");
                Console.WriteLine("1) Kritik Stok Raporu");
                Console.WriteLine("2) Kategori Bazlı Ürün Raporu");
                Console.WriteLine("3) Toplam Envanter Değeri");
                Console.WriteLine("4) En Çok Satan 5 Ürün");
                Console.WriteLine("5) Tedarikçi Raporu");
                Console.WriteLine("6) Son Kullanma Tarihi Yaklaşanlar");
                Console.WriteLine("7) Tüm Ürün ve Tedarikçi Raporları");
                Console.WriteLine("0) Geri");

                switch (HelperMethods.ReadInt("Seçiminiz: ", 0, 7))
                {
                    case 1:
                        PrintTitle("KRİTİK STOK RAPORU");
                        PrintProductTable(reportService.GetCriticalProducts());
                        break;
                    case 2:
                        foreach (var item in reportService.GetProductsByCategory())
                        {
                            PrintTitle(item.Key.Name);
                            PrintProductTable(item.Value);
                        }
                        break;
                    case 3:
                        Console.WriteLine($"Toplam envanter değeri: {reportService.GetTotalInventoryValue():C2}");
                        break;
                    case 4:
                        PrintTopSellingProducts();
                        break;
                    case 5:
                        PrintTitle("TEDARİKÇİ RAPORU");
                        PrintSuppliers();
                        break;
                    case 6:
                        PrintExpiringProducts();
                        break;
                    case 7:
                        PrintTitle("TÜM RAPORLAR");
                        foreach (var item in reportService.GetAllReportables())
                        {
                            Console.WriteLine(item.GetReport());
                        }
                        break;
                    case 0: return;
                }
            }
        }

        private void PrintTopSellingProducts()
        {
            PrintTitle("EN ÇOK SATAN 5 ÜRÜN");
            var topSelling = reportService.GetTopSellingProducts();
            if (topSelling.Count == 0)
            {
                Console.WriteLine("Henüz satış yapılmadı.");
                return;
            }

            int order = 1;
            foreach (var item in topSelling)
            {
                Console.WriteLine($"{order}. {item.Product.Name} - {item.TotalSold} adet");
                order++;
            }
        }

        private void PrintExpiringProducts()
        {
            PrintTitle("SON KULLANMA TARİHİ YAKLAŞANLAR");
            var expiring = reportService.GetExpiringProducts();
            if (expiring.Count == 0)
            {
                Console.WriteLine("Son kullanma tarihi yaklaşan ürün yok.");
                return;
            }

            foreach (var item in expiring)
            {
                Console.WriteLine($"{item.ExpirationDate:dd.MM.yyyy} - {item.Name} (Stok: {item.Stock})");
            }
        }
        #endregion

        #region Ortak Metotlar
        private void PrintProductTable(IEnumerable<Product> products)
        {
            Console.WriteLine($"{"Id",-5}{"Ürün",-22}{"Kategori",-14}{"Fiyat",14}{"Stok",8}{"Kritik",8}  Tedarikçi");
            PrintLine();
            int count = 0;
            foreach (var item in products)
            {
                Console.WriteLine($"{item.Id,-5}{Shorten(item.Name, 20),-22}{Shorten(item.Category.Name, 12),-14}{item.GetFinalPrice(),14:C2}{item.Stock,8}{item.CriticalLevel,8}  {item.Supplier.CompanyName}");
                count++;
            }
            PrintLine();
            Console.WriteLine($"Toplam {count} ürün.");
        }

        private void PrintSingleProduct(Product? product)
        {
            if (product == null)
            {
                Console.WriteLine("Ürün bulunamadı.");
                return;
            }
            PrintProductTable(new List<Product> { product });
        }

        private void PrintCategories()
        {
            foreach (var item in inventoryService.GetAllCategories())
            {
                Console.WriteLine($"{item.Id}) {item.Name} - {item.Description}");
            }
        }

        private void PrintSuppliers()
        {
            foreach (var item in inventoryService.GetAllSuppliers())
            {
                Console.WriteLine($"{item.Id}) {item.GetReport()}");
            }
        }

        private Product? SelectProduct()
        {
            int id = HelperMethods.ReadInt("Ürün Id (vazgeçmek için 0): ", 0, int.MaxValue);
            if (id == 0) return null;

            Product? product = inventoryService.GetProductById(id);
            if (product == null) Console.WriteLine("Bu Id ile kayıtlı ürün bulunamadı.");
            return product;
        }

        private Category? SelectCategory()
        {
            PrintCategories();
            while (true)
            {
                int id = HelperMethods.ReadInt("Kategori Id (vazgeçmek için 0): ", 0, int.MaxValue);
                if (id == 0) return null;

                Category? category = inventoryService.GetAllCategories().FirstOrDefault(x => x.Id == id);
                if (category != null) return category;
                Console.WriteLine("Bu Id ile kayıtlı kategori bulunamadı.");
            }
        }

        private Supplier? SelectSupplier()
        {
            foreach (var item in inventoryService.GetAllSuppliers())
            {
                Console.WriteLine($"{item.Id}) {item.CompanyName}");
            }
            while (true)
            {
                int id = HelperMethods.ReadInt("Tedarikçi Id (vazgeçmek için 0): ", 0, int.MaxValue);
                if (id == 0) return null;

                Supplier? supplier = inventoryService.GetAllSuppliers().FirstOrDefault(x => x.Id == id);
                if (supplier != null) return supplier;
                Console.WriteLine("Bu Id ile kayıtlı tedarikçi bulunamadı.");
            }
        }

        private bool CheckPermission(bool hasPermission)
        {
            if (!hasPermission) Console.WriteLine("Bu işlem için yetkiniz yok.");
            return hasPermission;
        }

        private bool Confirm(string message)
        {
            return HelperMethods.ReadInt($"{message} (1: Evet, 0: Hayır): ", 0, 1) == 1;
        }

        private string ReadRequiredString(string message)
        {
            while (true)
            {
                string text = HelperMethods.ReadString(message).Trim();
                if (text != "") return text;
                Console.WriteLine("Bu alan boş bırakılamaz.");
            }
        }

        private DateTime ReadDate(string message)
        {
            while (true)
            {
                string text = HelperMethods.ReadString(message).Trim();
                if (DateTime.TryParseExact(text, "dd.MM.yyyy", CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Tarihi gg.aa.yyyy şeklinde girin. Örnek: 25.03.2027");
            }
        }

        private string Shorten(string text, int length)
        {
            return text.Length <= length ? text : text.Substring(0, length - 1) + "…";
        }

        private void PrintTitle(string title)
        {
            Console.WriteLine();
            Console.WriteLine($"===== {title} =====");
        }

        private void PrintLine()
        {
            Console.WriteLine(new string('-', 88));
        }
        #endregion
    }


}
