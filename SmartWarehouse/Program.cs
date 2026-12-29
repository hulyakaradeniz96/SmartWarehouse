using SmartWarehouse.Models;
using SmartWarehouse.Helpers;
using SmartWarehouse.Services;


Console.OutputEncoding = System.Text.Encoding.UTF8;
Admin admin = new Admin("admin", "1234", "Hafsa Eker");
Admin admin2 = new Admin("admin2", "6789", "Celal Eker");

Staff staff = new Staff("staff", "1111", "Hamza Eker");
Staff staff2 = new Staff("staff", "2222", "Ömer Eker");

Welcome();
GetLoginInfo();

void GetLoginInfo()
{
    bool succesfulEntrance=false;
    while (!succesfulEntrance)
    {
        string username = HelperMethods.ReadString("Kullanıcı ismi:");
        string password = HelperMethods.ReadString("Şifre:");
        //if(AuthService.Login(username, password))
        //{
        //    Console.WriteLine("Başarılı giriş");
        //    succesfulEntrance = true;
        //}
    }

    Console.WriteLine("Başarılı giriş");
}

void Welcome()
{
    Console.WriteLine("=====AKILLI DEPO SİSTEMİ=====");
    
    
}