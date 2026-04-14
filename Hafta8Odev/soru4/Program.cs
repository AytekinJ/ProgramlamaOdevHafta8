abstract class Sekil
{
    public string SekilAdi { get; set; }

    public Sekil(string sekilAdi)
    {
        SekilAdi = sekilAdi;
    }

    public abstract double Alan();

    public void BilgiYazdir()
    {
        Console.WriteLine($"Şekil      : {SekilAdi}");
        Console.WriteLine($"Alan       : {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}


class Daire : Sekil
{
    public double Yaricap { get; set; }

    public Daire(double yaricap) : base("Daire")
    {
        Yaricap = yaricap;
    }

    
    public override double Alan()
    {
        return Math.PI * Yaricap * Yaricap;
    }

    public void DetayYazdir()
    {
        Console.WriteLine($"Şekil      : {SekilAdi}");
        Console.WriteLine($"Yarıçap    : {Yaricap}");
        Console.WriteLine($"Formül     : π x r²");
        Console.WriteLine($"Alan       : π x {Yaricap}² = {Alan():F4}");
        Console.WriteLine(new string('-', 35));
    }
}


class Dikdortgen : Sekil
{
    public double Genislik { get; set; }
    public double Yukseklik { get; set; }

    public Dikdortgen(double genislik, double yukseklik) : base("Dikdörtgen")
    {
        Genislik = genislik;
        Yukseklik = yukseklik;
    }

    
    public override double Alan()
    {
        return Genislik * Yukseklik;
    }

    public void DetayYazdir()
    {
        Console.WriteLine($"Şekil      : {SekilAdi}");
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
        Console.WriteLine("   ABSTRACT SINIF İLE ALAN HESABI       ");
        Console.WriteLine("========================================\n");

        
        Daire daire = new Daire(7);
        Dikdortgen dikdortgen = new Dikdortgen(5, 8);

        Console.WriteLine("--- Detaylı Alan Hesapları ---\n");
        daire.DetayYazdir();
        Console.WriteLine();
        dikdortgen.DetayYazdir();

        Console.WriteLine("\n--- Abstract Sınıf Referansı ile Polimorfizm ---");

        
        List<Sekil> sekiller = new List<Sekil>
            {
                new Daire(3),
                new Daire(10),
                new Dikdortgen(4, 6),
                new Dikdortgen(12, 2)
            };

        foreach (Sekil sekil in sekiller)
        {
            
            sekil.BilgiYazdir();
        }

        Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
        Console.ReadKey();
    }
}
