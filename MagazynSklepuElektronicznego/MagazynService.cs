using System.Text.Json;

namespace MagazynElektroniki;

public interface IMagazynService
{
    void DodajUrzadzenie(Urzadzenie urzadzenie);
    void UsunUrzadzenie(int id); // Zmiana: usuwamy po ID (int)
    List<Urzadzenie> PobierzWszystkie();
    List<Urzadzenie> SzukajPoCenie(decimal min, decimal max);
    void ZapiszStan();
    void WczytajStan();
}

public class MagazynService : IMagazynService
{   //Kolekcje generyczne-przechowywanie dynamiccznej listy obiektów
    private List<Urzadzenie> _magazyn = new List<Urzadzenie>();// ukrywanie wewnętrznych danych klasy
    private const string SciezkaPliku = "magazyn_data.json";
    
    // Zmienna do pilnowania kolejności ID
    private int _nastepneId = 1;

    public void DodajUrzadzenie(Urzadzenie urzadzenie)
    {
     
        urzadzenie.Id = _nastepneId;
        _nastepneId++; 
        
        _magazyn.Add(urzadzenie);// dodanie do kolekcji
        Console.WriteLine($"Dodano pomyślnie produkt o ID: {urzadzenie.Id}");
    }

    public void UsunUrzadzenie(int id)
    {
        // Szukanie po ID
        var doUsuniecia = _magazyn.FirstOrDefault(u => u.Id == id);
        
        if (doUsuniecia != null)
        {
            _magazyn.Remove(doUsuniecia);// usunięcie z kolekcji
            Console.WriteLine($"Usunięto produkt: {doUsuniecia.Producent} {doUsuniecia.Model} (ID: {id})");
        }
        else
        {
            Console.WriteLine($"Nie znaleziono produktu o ID: {id}");
        }
    }

    public List<Urzadzenie> PobierzWszystkie()
    {
        // Sortujemy po ID dla porządku
        return _magazyn.OrderBy(u => u.Id).ToList();
    }

    public List<Urzadzenie> SzukajPoCenie(decimal min, decimal max)
    {
        return _magazyn
            .Where(u => u.Cena >= min && u.Cena <= max)
            .OrderBy(u => u.Cena)
            .ToList();
    }

    public void ZapiszStan()//zapisywanie do pliku(JSON)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string jsonString = JsonSerializer.Serialize(_magazyn, options);
        File.WriteAllText(SciezkaPliku, jsonString);
        Console.WriteLine("Zapisano bazę do pliku JSON.");
    }

    public void WczytajStan()
    {
        if (!File.Exists(SciezkaPliku))
        {
            Console.WriteLine("Brak pliku zapisu. Tworzę dane startowe...");
            // Dane testowe
            DodajUrzadzenie(new Laptop("XPS 15", "Dell", "Intel i7", "RTX 3050", 8500m));
            DodajUrzadzenie(new Telefon("Galaxy S23", "Samsung", 256, 4200m));
            DodajUrzadzenie(new KomputerStacjonarny("Predator", "Acer", "Intel i9", "RTX 4090", 12000m));
            return;
        }
//odczyt z pliku JSON
        string jsonString = File.ReadAllText(SciezkaPliku);
        try 
        {
            _magazyn = JsonSerializer.Deserialize<List<Urzadzenie>>(jsonString) ?? new List<Urzadzenie>();
            
            // WAŻNE: Po wczytaniu musimy ustawić _nastepneId na (największe ID + 1)
            // żeby nowe produkty nie miały tych samych numerów co stare.
            if (_magazyn.Any())
            {
                _nastepneId = _magazyn.Max(u => u.Id) + 1;
            }
            
            Console.WriteLine($"Wczytano {_magazyn.Count} produktów z pliku.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Błąd odczytu pliku: {ex.Message}");
        }
    }
}