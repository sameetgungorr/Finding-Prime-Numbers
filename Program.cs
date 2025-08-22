using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FindingPrimeNumbers
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int kontrol = 0;
            Console.Write("Sayı Girin : ");
            int girilenSayi = Convert.ToInt32(Console.ReadLine());

            for (int i = 2; i < girilenSayi; i++)
            {
                if (girilenSayi % i == 0)
                    kontrol++;
            }

            if (kontrol != 0)
                Console.WriteLine("Girdiğiniz sayı asal değildir.");
            else
                Console.WriteLine("Girdiğiniz sayı asaldır.");

            Console.WriteLine("1 - 100 arasındaki asal sayılar:");

            for (int i = 2; i <= 100; i++)
            {
                int kontrol2 = 0;

                for (int j = 2; j < i; j++)
                {
                    if (i % j == 0)
                    {
                        kontrol2 = 1;
                        break;
                    }
                }

                if (kontrol2 == 0)
                {
                    Console.Write(i + " ");
                }
            }
            Console.ReadKey();
    }
    }
}
