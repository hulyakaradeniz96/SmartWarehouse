

PRODUCT
1-Bozulabilir ürünlerin Son gününe 7 gün kala fiyata %25 indirim uygulanmıştır.

CATEGORY
1-Her category'nin bir anahtar olduğu ve kendi bölümünün product'larını liste şeklinde tuttuğu bir sözlük mevcut.
2-Sözlük önce `GetHashCode()` ile anahtarın bulunduğu bölmeye gider, sonra `Equals()` ile doğru anahtar olup olmadığını kontrol eder. Bu nedenle iki metot birlikte override edildi ve ikisi de `Id` üzerinden çalışıyor.

DTO's
1-CartItem=> Satıştaki Sepeti temsil ediyor. Data'ları taşımak için üretilen bir sınıf.
2-SaleSummary=> Satış Sonrası fiyat ve ürünlerin olduğu bilgileri özet olarak içeren class.
3-TopSellingProduct=> En çok satanlar raporunda ürünü ve toplam satılan adedini birlikte taşıyor.

USER
1-User abstract sınıf, Admin ve Staff ondan türüyor. Yetki metotları User'da gövdesiz tanımlı.
2-Şifre private tutuluyor ve dışarıdan okunamıyor. Kontrol sadece CheckPassword() ile yapılıyor(Encupsulation).

SUPPLIER
1-Her tedarikçi sağladığı ürünleri kendi listesinde tutuyor. Rapordaki ürün sayısı bu listeden geliyor.

STOCK
1-Stok sadece IncreaseStock() ve DecreaseStock() ile değişiyor, negatife düşemiyor,dışarıdan direk müdahele edilemiyor.
2-Yetersiz stokta InsufficientStockException fırlatılıyor.
3-Her giriş, çıkış ve satış; tarih, kullanıcı, miktar ve tür bilgisiyle StockMovement olarak kaydediliyor.

REPOSITORY
1-Repository<T> kayıtları bellekte, gizli bir listede tutuyor. Program kapanınca veriler silinir, açılışta SeedData ile yeniden yüklenir.
2-Product, Category, Supplier, StockMovement ve User için kullanıldı.

SERVICES
1-AuthService=> Giriş, çıkış ve aktif kullanıcı.
2-InventoryService=> Ürün, kategori, tedarikçi, stok ve satış işlemleri. Kategori sözlüğünü de güncel tutuyor.
3-SearchService=> Arama ve filtreleme.
4-ReportService=> Raporlar.

SATIŞ
1-Satıştan önce sepetteki bütün ürünlerin stoğu kontrol ediliyor, sonra stoklar düşülüyor. Böylece satış yarıda kalmıyor.
2-Satış fiyatları KDV hariç kabul edildi, toplama %20 KDV ekleniyor.

ARAMA ALGORİTMALARI
1-Doğrusal arama=> Listeyi baştan sona gezer. Ada göre kısmi aramada kullanıldı.
2-İkili arama=> Her adımda listenin yarısını eler. Ön koşulu, listenin aranan alana (Id) göre sıralı olmasıdır.
3-Elle yazılan ve LINQ=> LINQ daha kısa ve okunaklıdır, küçük listelerde yeterlidir. Where ve FirstOrDefault da arka planda doğrusal arama yapar. Büyük ve zaten sıralı listelerde ikili arama çok daha hızlıdır. Her aramada yeniden sıralama yapılırsa bu avantaj kaybolur.
LINQ KULLANIMI
1-Where=> Kritik stoktaki ürünleri bulurken ve filtrelemelerde kullandım.
2-Select=> Sepetten kritik ürünleri seçerken ve en çok satanlar raporunda.
3-GroupBy=> En çok satanlarda satışları ürüne göre gruplamak için.
4-OrderBy=> Son kullanma tarihi en yakın olan ürün üstte çıksın diye.
5-OrderByDescending=> En çok satanları çoktan aza sıralarken.
6-Take=> En çok satan ilk 5 ürünü almak için.
7-Sum=> Toplam envanter değeri ve sepet toplamında.
8-FirstOrDefault=> Id ile ürün bulurken, girişte ve sepete eklerken.
9-Any=> Repository'de aynı Id var mı diye bakarken.

GİRİŞ BİLGİLERİ
1-Yönetici=> admin / 1234
2-Personel=> personel / 1234
