class Oyuncu
{
    public string Ad { get; set; }
    public int SaglikPuani { get; set; }

    public Oyuncu(string ad, int saglikPuani)
    {
        Ad = ad;
        SaglikPuani = saglikPuani;
    }
    
    public virtual void Dovus()
    {
        Console.WriteLine($"{Ad} dövüşüyor...");
    }

    public void BilgiYazdir()
    {
        Console.WriteLine($"Karakter: {Ad} | Sağlık: {SaglikPuani}");
    }
}


class DemirYumruk : Oyuncu
{
    public int YumrukGucu { get; set; }

    public DemirYumruk(string ad, int saglikPuani, int yumrukGucu)
        : base(ad, saglikPuani)
    {
        YumrukGucu = yumrukGucu;
    }

    public override void Dovus()
    {
        Console.WriteLine($"{Ad} çok iyi yumruk atar. Yumruk gücü: {YumrukGucu}");
    }

    public void OzelHareket()
    {
        Console.WriteLine($"{Ad} 'Demir Yumruk' özel hareketini kullanıyor! Çift hasar verdi!");
    }
}


class UcanTekme : Oyuncu
{
    public int TekmeHizi { get; set; }

    public UcanTekme(string ad, int saglikPuani, int tekmeHizi)
        : base(ad, saglikPuani)
    {
        TekmeHizi = tekmeHizi;
    }

    public override void Dovus()
    {
        Console.WriteLine($"{Ad} çok iyi tekme atar. Tekme hızı: {TekmeHizi} km/s");
    }

    public void OzelHareket()
    {
        Console.WriteLine($"{Ad} 'Uçan Tekme' özel hareketini kullanıyor! Rakip havaya uçtu!");
    }
}


class GizliSamurai : Oyuncu
{
    public string SilahTipi { get; set; }

    public GizliSamurai(string ad, int saglikPuani, string silahTipi)
        : base(ad, saglikPuani)
    {
        SilahTipi = silahTipi;
    }

    public override void Dovus()
    {
        Console.WriteLine($"{Ad} görünmezden saldırır! Silah: {SilahTipi}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("        DÖVÜŞÇÜ KARAKTERLER             ");
        Console.WriteLine("========================================\n");

        Oyuncu oyuncu1 = new DemirYumruk("Ali Demir", 100, 85);
        Oyuncu oyuncu2 = new UcanTekme("Kemal Uçar", 90, 120);
        Oyuncu oyuncu3 = new GizliSamurai("Hanzou", 80, "Katana");

        Console.WriteLine("--- Karakter Bilgileri ---");
        oyuncu1.BilgiYazdir();
        oyuncu2.BilgiYazdir();
        oyuncu3.BilgiYazdir();

        Console.WriteLine("\n--- Dövüş Sahnesi (Polimorfizm) ---");

        List<Oyuncu> karakterler = new List<Oyuncu> { oyuncu1, oyuncu2, oyuncu3 };

        foreach (Oyuncu karakter in karakterler)
        {
            karakter.Dovus();
        }

        Console.WriteLine("\n--- Özel Hareketler ---");

        if (oyuncu1 is DemirYumruk dy)
            dy.OzelHareket();

        if (oyuncu2 is UcanTekme ut)
            ut.OzelHareket();

        Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
        Console.ReadKey();
    }
}