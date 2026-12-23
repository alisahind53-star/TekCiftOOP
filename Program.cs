using System;

class Sayi
{
    private int deger;

    public int Deger
    {
        get { return deger; }
        set
        {
            if (value >= 0)
                deger = value;
            else
                Console.WriteLine("Negatif sayı girilemez!");
        }
    }

    public bool CiftMi()
    {
        return deger % 2 == 0;
    }
}

class Program
{
    static void Main()
    {
        Console.Write("Bir sayı giriniz: ");

        if (!int.TryParse(Console.ReadLine(), out int girilen) || girilen < 0)
        {
            Console.WriteLine("Lütfen 0 veya daha büyük bir tam sayı giriniz.");
            return;
        }

        Sayi sayi = new Sayi();
        sayi.Deger = girilen;

        string sonuc = sayi.CiftMi() ? "çift" : "tek";
        Console.WriteLine($"{sayi.Deger} sayısı {sonuc} sayıdır.");
    }
}