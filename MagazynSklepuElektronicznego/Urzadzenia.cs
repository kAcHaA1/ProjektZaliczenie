using System.Text.Json.Serialization;

namespace MagazynElektroniki;

[JsonDerivedType(typeof(Laptop), typeDiscriminator: "laptop")]
[JsonDerivedType(typeof(Telefon), typeDiscriminator: "telefon")]
[JsonDerivedType(typeof(KomputerStacjonarny), typeDiscriminator: "komputer")]
public abstract class Urzadzenie// klasa bazowa dziedziczenia
{
    
    public int Id { get; set; }
    public string Model { get; set; }
    public string Producent { get; set; }
    public decimal Cena { get; set; }

    protected Urzadzenie(string model, string producent, decimal cena)
    {
        Model = model;
        Producent = producent;
        Cena = cena;
    }

    public virtual string PobierzSzczegoly()
    {
        // Formatowanie ID, np. [1], [2]
        return $"[{Id}] {Producent} {Model} - {Cena:C}";
    }
}
//Dziedziczenie
public class Laptop : Urzadzenie //Klasa pochodna- dziedzicząca
{
    public string Procesor { get; set; }
    public string KartaGraficzna { get; set; }

    public Laptop(string model, string producent, string procesor, string kartaGraficzna, decimal cena) 
        : base(model, producent, cena)// przekazywanie danych do klasy bazowej(base)
    {
        Procesor = procesor;
        KartaGraficzna = kartaGraficzna;
    }

    public override string PobierzSzczegoly()////Polimorfizm-override, nadpisane metody w klasie pochodnej
    {//wywoluje wersje bazowa i dokleja specyficzne dane
        return $"{base.PobierzSzczegoly()} | Typ: Laptop | CPU: {Procesor}, GPU: {KartaGraficzna}";
    }
}

public class Telefon : Urzadzenie
{
    public int PamiecGB { get; set; }

    public Telefon(string model, string producent, int pamiecGB, decimal cena) 
        : base(model, producent, cena)
    {
        PamiecGB = pamiecGB;
    }

    public override string PobierzSzczegoly() 
    {
        return $"{base.PobierzSzczegoly()} | Typ: Telefon | Pamięć: {PamiecGB} GB";
    }
}

public class KomputerStacjonarny : Urzadzenie
{
    public string Procesor { get; set; }
    public string KartaGraficzna { get; set; }

    public KomputerStacjonarny(string model, string producent, string procesor, string kartaGraficzna, decimal cena) 
        : base(model, producent, cena)
    {
        Procesor = procesor;
        KartaGraficzna = kartaGraficzna;
    }

    public override string PobierzSzczegoly()
    {
        return $"{base.PobierzSzczegoly()} | Typ: PC | CPU: {Procesor}, GPU: {KartaGraficzna}";
    }
}