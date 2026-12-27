

PRODUCT
1-Bozulabilir ürünlerin Son gününe 7 gün kala fiyata %25 indirim uygulanmıştır.

CATEGORY
1-Her category'nin bir anahtar olduğu ve kendi bölümünün product'larını liste şeklinde tuttuğu bir sözlük mevcut.
2-Sözlük önce `GetHashCode()` ile anahtarın bulunduğu bölmeye gider, sonra `Equals()` ile doğru anahtar olup olmadığını kontrol eder. Bu nedenle iki metot birlikte override edildi ve ikisi de `Id` üzerinden çalışıyor.

DTO's
1-CartItem=> Satıştaki Sepeti temsil ediyor. Data'ları taşımak için üretilen bir sınıf.
2-SaleSummary=> Satış Sonrası fiyat ve ürünlerin olduğu bilgileri özet olarak içeren class.