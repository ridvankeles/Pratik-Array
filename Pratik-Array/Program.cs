using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        // 1 - 10 adet tam sayı verisi alacak bir dizi tanımlıyoruz
        int[] sayilar = new int[10];

        // 2 - Diziyi for döngüsü ile dolduruyoruz
        for (int i = 0; i < sayilar.Length; i++)
        {
            Console.Write($"{i + 1}. sayıyı giriniz: ");
            sayilar[i] = Convert.ToInt32(Console.ReadLine());
        }

        Console.WriteLine("\n--- Dizinin Elemanları ---");
        // Foreach ile ekrana yazıyoruz
        foreach (int s in sayilar)
        {
            Console.Write(s + " ");
        }

        // 3 - Kullanıcıdan yeni bir değer alıyoruz (11. eleman)
        Console.Write("\n\nYeni bir sayı giriniz (11. eleman): ");
        int yeniSayi = Convert.ToInt32(Console.ReadLine());

        // Diziler sabit boyutlu olduğu için List kullanarak ekleme yapıyoruz
        List<int> liste = new List<int>(sayilar);
        liste.Add(yeniSayi);

        // 4 - Büyükten küçüğe sıralayıp ekrana yazdırıyoruz
        liste.Sort();       // küçükten büyüğe sıralar
        liste.Reverse();    // ters çevir -> büyükten küçüğe

        Console.WriteLine("\n--- Büyükten Küçüğe Sıralama ---");
        foreach (int s in liste)
        {
            Console.Write(s + " ");
        }
    }
}