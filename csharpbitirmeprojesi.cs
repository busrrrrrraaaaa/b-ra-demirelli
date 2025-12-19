using System;
using System.Collections.Generic;
using System.Linq;

class Arac
{
    public string Plaka;
    public string MarkaModel;
    public double GunlukFiyat;
}
class Rezervasyon
{
    public string Plaka;
    public DateTime Baslangic;
    public DateTime Bitis;
}



class Firma
{
    public List<Arac> Araclar = new List<Arac>();
    public List<Rezervasyon> Rezervasyonlar = new List<Rezervasyon>();

    public bool AracMusaitMi(string plaka, DateTime bas, DateTime bit)
    {
        foreach (var r in Rezervasyonlar)
        {
            if (r.Plaka == plaka)
            {
                if (bas <= r.Bitis && bit >= r.Baslangic)
                    return false;
            }
        }
        return true;
    }

    public List<string> MusaitAraclariGetir(DateTime baslangic, DateTime bitis)
    {
        List<string> musaitler = new List<string>();

        foreach (var arac in Araclar)
        {
            if (AracMusaitMi(arac.Plaka, baslangic, bitis))
                musaitler.Add(arac.Plaka);
        }

        return musaitler;
    }

    public double AracGunlukFiyatiniGetir(string plaka)
    {
        var arac = Araclar.FirstOrDefault(a => a.Plaka == plaka);
        return arac != null ? arac.GunlukFiyat : 0;
    }

    public void RezervasyonEkle(string plaka, DateTime bas, DateTime bit)
    {
        if (!AracMusaitMi(plaka, bas, bit))
        {
            Console.WriteLine("Araç bu tarihlerde müsait değil.");
            return;
        }

        Rezervasyonlar.Add(new Rezervasyon
        {
            Plaka = plaka,
            Baslangic = bas,
            Bitis = bit
        });

        int gun = (bit - bas).Days + 1;
        double fiyat = gun * AracGunlukFiyatiniGetir(plaka);

        Console.WriteLine("Rezervasyon eklendi.");
        Console.WriteLine("Toplam Ücret: " + fiyat + " TL");
    }
}
class Program
{
    static void Main()
    {
        Firma firma = new Firma();

       

        Console.Write("Plaka: ");
        string plaka = Console.ReadLine();

        Console.Write("Başlangıç Tarihi (gg.aa.yyyy): ");
        DateTime bas = DateTime.Parse(Console.ReadLine());

        Console.Write("Bitiş Tarihi (gg.aa.yyyy): ");
        DateTime bit = DateTime.Parse(Console.ReadLine());

        firma.RezervasyonEkle(plaka, bas, bit);

        Console.ReadLine();
    }
}

