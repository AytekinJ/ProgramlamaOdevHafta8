interface ISekil
{
    double Alan();
    void BilgiYazdir();
}



class Daire : ISekil
{
    public string Ad { get; } = "Daire";
    public double Yaricap { get; set; }

    public Daire(double yaricap)
    {
        Yaricap = yaricap;
    }

    public double Alan()
    {
        return Math.PI * Yaricap * Yaricap;
    }


    public void BilgiYazdir()
    {
        Console.WriteLine($"Şekil      : {Ad}");
        Console.WriteLine($"Yarıçap    : {Yaricap}");
        Console.WriteLine($"Formül     : π x r²");
        Console.WriteLine($"Alan       : π x {Yaricap}² ≈ {Alan():F4}");
        Console.WriteLine(new string('-', 35));
    }
}


class Dikdortgen : ISekil
{
    public string Ad { get; } = "Dikdörtgen";
    public double Genislik { get; set; }
    public double Yukseklik { get; set; }

    public Dikdortgen(double genislik, double yukseklik)
    {
        Genislik = genislik;
        Yukseklik = yukseklik;
    }


    public double Alan()
    {
        return Genislik * Yukseklik;
    }


    public void BilgiYazdir()
    {
        Console.WriteLine($"Şekil      : {Ad}");
        Console.WriteLine($"Genişlik   : {Genislik}");
        Console.WriteLine($"Yükseklik  : {Yukseklik}");
        Console.WriteLine($"Formül     : Genişlik x Yükseklik");
        Console.WriteLine($"Alan       : {Genislik} x {Yukseklik} = {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}


class Ucgen : ISekil
{
    public string Ad { get; } = "Üçgen";
    public double Taban { get; set; }
    public double Yukseklik { get; set; }

    public Ucgen(double taban, double yukseklik)
    {
        Taban = taban;
        Yukseklik = yukseklik;
    }

    public double Alan()
    {
        return (Taban * Yukseklik) / 2.0;
    }

    public void BilgiYazdir()
    {
        Console.WriteLine($"Şekil      : {Ad}");
        Console.WriteLine($"Taban      : {Taban}");
        Console.WriteLine($"Yükseklik  : {Yukseklik}");
        Console.WriteLine($"Formül     : (Taban x Yükseklik) / 2");
        Console.WriteLine($"Alan       : ({Taban} x {Yukseklik}) / 2 = {Alan():F2}");
        Console.WriteLine(new string('-', 35));
    }
}

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("========================================");
        Console.WriteLine("   INTERFACE İLE ALAN HESABI            ");
        Console.WriteLine("========================================\n");


        ISekil daire = new Daire(5);
        ISekil dikdortgen = new Dikdortgen(6, 9);
        ISekil ucgen = new Ucgen(4, 10);

        Console.WriteLine("--- Her Şeklin Alan Bilgisi ---\n");
        daire.BilgiYazdir();
        Console.WriteLine();
        dikdortgen.BilgiYazdir();
        Console.WriteLine();
        ucgen.BilgiYazdir();

        Console.WriteLine("\n--- Interface Listesi ile Polimorfik Erişim ---");
        List<ISekil> sekiller = new List<ISekil>
            {
                new Daire(3),
                new Dikdortgen(7, 2),
                new Ucgen(5, 8)
            };

        foreach (ISekil sekil in sekiller)
        {

            Console.WriteLine($"{sekil.GetType().Name,-15} Alan = {sekil.Alan():F2}");
        }


        Console.WriteLine("\n--- Abstract Sınıf vs Interface Farkı ---");
        Console.WriteLine("Abstract Sınıf:");
        Console.WriteLine("  * 'abstract' anahtar kelimesi kullanılır.");
        Console.WriteLine("  * İçinde gövdeli (implement edilmiş) metotlar olabilir.");
        Console.WriteLine("  * Bir sınıf yalnızca 1 abstract sınıftan miras alabilir.");
        Console.WriteLine("  * 'is-a' ilişkisi kurar (bir Daire bir Şekildir).");
        Console.WriteLine();
        Console.WriteLine("Interface:");
        Console.WriteLine("  * 'interface' anahtar kelimesi kullanılır.");
        Console.WriteLine("  * Yalnızca imzalar içerir (C# 8+ default impl. hariç).");
        Console.WriteLine("  * Bir sınıf birden fazla interface uygulayabilir.");
        Console.WriteLine("  * 'can-do' ilişkisi kurar (Daire alan hesaplayabilir).");

        Console.WriteLine("\nProgram tamamlandı. Çıkmak için bir tuşa basın...");
        Console.ReadKey();
    }
}
