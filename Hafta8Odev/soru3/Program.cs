class Sekil
{
    public double Genislik { get; set; }
    public double Yukseklik { get; set; }

    public Sekil(double genislik, double yukseklik)
    {
        Genislik = genislik;
        Yukseklik = yukseklik;
    }

    public virtual double Alan()
    {
        return Genislik * Yukseklik;
    }

    public virtual void BilgiYazdir()
    {
        Console.WriteLine($"Şekil Adı  : {GetType().Name}");
        Console.WriteLine($"Genişlik   : {Genislik}");
        Console.WriteLine($"Yükseklik  : {Yukseklik}");
        Console.WriteLine($"Alan       : {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}

class Ucgen : Sekil
{
    public Ucgen(double taban, double yukseklik)
        : base(taban, yukseklik) { }

    public override double Alan()
    {
        return (Genislik * Yukseklik) / 2.0;
    }

    public override void BilgiYazdir()
    {
        Console.WriteLine($"Şekil Adı  : Üçgen");
        Console.WriteLine($"Taban      : {Genislik}");
        Console.WriteLine($"Yükseklik  : {Yukseklik}");
        Console.WriteLine($"Formül     : (Taban x Yükseklik) / 2");
        Console.WriteLine($"Alan       : ({Genislik} x {Yukseklik}) / 2 = {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}

class Kare : Sekil
{
    public Kare(double kenar)
        : base(kenar, kenar) { }

    public override double Alan()
    {
        return Genislik * Genislik;
    }

    public override void BilgiYazdir()
    {
        Console.WriteLine($"Şekil Adı  : Kare");
        Console.WriteLine($"Kenar      : {Genislik}");
        Console.WriteLine($"Formül     : Kenar x Kenar");
        Console.WriteLine($"Alan       : {Genislik} x {Genislik} = {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}

class Dikdortgen : Sekil
{
    public Dikdortgen(double genislik, double yukseklik)
        : base(genislik, yukseklik) { }

    public override double Alan()
    {
        return Genislik * Yukseklik;
    }

    public override void BilgiYazdir()
    {
        Console.WriteLine($"Şekil Adı  : Dikdörtgen");
        Console.WriteLine($"Genişlik   : {Genislik}");
        Console.WriteLine($"Yükseklik  : {Yukseklik}");
        Console.WriteLine($"Formül     : Genişlik x Yükseklik");
        Console.WriteLine($"Alan       : {Genislik} x {Yukseklik} = {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("   POLİMORFİZM İLE ALAN HESABI          ");
        Console.WriteLine("========================================\n");

        List<Sekil> sekiller = new List<Sekil>
            {
                new Ucgen(6, 4),
                new Kare(5),
                new Dikdortgen(8, 3)
            };


        foreach (Sekil sekil in sekiller)
        {
            sekil.BilgiYazdir();
            Console.WriteLine();
        }


        Console.WriteLine("--- Alan() Polimorfizm Özeti ---");
        foreach (Sekil sekil in sekiller)
        {
            Console.WriteLine($"{sekil.GetType().Name,-15} Alan = {sekil.Alan():F2}");
        }

        Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
        Console.ReadKey();
    }
}
