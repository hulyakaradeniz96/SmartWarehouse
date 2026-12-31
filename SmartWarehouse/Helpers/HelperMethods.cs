using System;
using System.Collections.Generic;
using System.Text;

namespace SmartWarehouse.Helpers
{
    public static class HelperMethods
    {
        public static int ReadInt(string message, int min, int max)
        {
            while (true)
            {
                Console.WriteLine(message);

                if ((int.TryParse(Console.ReadLine(), out int result)) && result >= min && result <= max)
                {
                    return result;
                }
                else
                {
                    Console.WriteLine("Lütfen geçerli bir sayı giriniz.");
                }

            }
        }




        public static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.WriteLine(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal result) && result >= 0)
                {
                    return result;
                }

                Console.WriteLine("Lütfen sıfır veya pozitif geçerli bir sayı giriniz.");
            }
        }

        public static string ReadString(string message)
        {
            Console.WriteLine(message);
            return Console.ReadLine() ?? "";
        }

        public static bool CheckPositiveNumber(decimal number)//decimal=>parada da kontrol
        {
            if (number < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Sayı negatif olamaz.");
            }
            else if (number == 0)
            {
                throw new ArgumentOutOfRangeException(nameof(number), "Miktar 0'dan büyük olmalı.");
            }
            else
            {
                return true;
            }
        }

    }
}
