class Satranc
{
    public string TasAdi { get; set; }
    public string Renk { get; set; }
    public string Konum { get; set; }

    public Satranc(string tasAdi, string renk, string konum)
    {
        TasAdi = tasAdi;
        Renk = renk;
        Konum = konum;
    }

    public virtual void BilgiYazdir()
    {
        Console.WriteLine($"Taş: {TasAdi} | Renk: {Renk} | Konum: {Konum}");
    }
}

class Piyon : Satranc
{
    public bool IlkHamle { get; set; }

    public Piyon(string renk, string konum, bool ilkHamle = true)
        : base("Piyon", renk, konum)
    {
        IlkHamle = ilkHamle;
    }

    public override void BilgiYazdir()
    {
        base.BilgiYazdir();
        Console.WriteLine($"  --> İlk hamle hakkı: {(IlkHamle ? "Var (2 kare ilerleyebilir)" : "Yok (1 kare ilerler)")}");
    }
}

class Kale : Satranc
{
    public bool RokYapabilir { get; set; }

    public Kale(string renk, string konum, bool rokYapabilir = true)
        : base("Kale", renk, konum)
    {
        RokYapabilir = rokYapabilir;
    }

    public override void BilgiYazdir()
    {
        base.BilgiYazdir();
        Console.WriteLine($"  --> Rok yapabilir mi: {(RokYapabilir ? "Evet" : "Hayır")}");
    }

    public void HareketEt()
    {
        Console.WriteLine($"  --> {Renk} Kale yatay veya dikey hareket eder.");
    }
}

class Fil : Satranc
{
    public string KareTipi { get; set; }

    public Fil(string renk, string konum, string kareTipi)
        : base("Fil", renk, konum)
    {
        KareTipi = kareTipi;
    }

    public override void BilgiYazdir()
    {
        base.BilgiYazdir();
        Console.WriteLine($"  --> Kare tipi: {KareTipi} karelerde hareket eder.");
    }

    public void HareketEt()
    {
        Console.WriteLine($"  --> {Renk} Fil çapraz hareket eder.");
    }
}

class Vezir : Satranc
{
    public int HareketMenzili { get; set; }

    public Vezir(string renk, string konum)
        : base("Vezir", renk, konum)
    {
        HareketMenzili = 7;
    }

    public override void BilgiYazdir()
    {
        base.BilgiYazdir();
        Console.WriteLine($"  --> Menzil: Her yönde {HareketMenzili} kareye kadar hareket edebilir.");
    }

    public void HareketEt()
    {
        Console.WriteLine($"  --> {Renk} Vezir hem yatay/dikey hem çapraz hareket eder. En güçlü taş!");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("       SATRANÇ TAŞLARI BİLGİLERİ       ");
        Console.WriteLine("========================================\n");

        Piyon piyon1 = new Piyon("Beyaz", "E2", true);
        Piyon piyon2 = new Piyon("Siyah", "D7", false);

        Kale kale1 = new Kale("Beyaz", "A1", true);
        Kale kale2 = new Kale("Siyah", "H8", false);

        Fil fil1 = new Fil("Beyaz", "C1", "Beyaz");
        Fil fil2 = new Fil("Siyah", "F8", "Siyah");

        Vezir vezir1 = new Vezir("Beyaz", "D1");
        Vezir vezir2 = new Vezir("Siyah", "D8");

        List<Satranc> taslar = new List<Satranc>
        {
            piyon1, piyon2, kale1, kale2, fil1, fil2, vezir1, vezir2
        };

        foreach (var tas in taslar)
        {
            tas.BilgiYazdir();
            Console.WriteLine();
        }


        Console.WriteLine("--- Hareket Bilgileri ---");
        kale1.HareketEt();
        fil1.HareketEt();
        vezir1.HareketEt();

        Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
        Console.ReadKey();
    }
}

