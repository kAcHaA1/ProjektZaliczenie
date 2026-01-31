using MagazynElektroniki;

IMagazynService serwis = new MagazynService();
serwis.WczytajStan(); 

bool run = true;

do// Petla
{
    Console.Clear();
    Console.WriteLine("--- SYSTEM MAGAZYNOWY ---");
    Console.WriteLine("[1] Pokaż wszystko");
    Console.WriteLine("[2] Dodaj Laptopa");
    Console.WriteLine("[3] Dodaj Telefon");
    Console.WriteLine("[4] Dodaj Komputer PC");
    Console.WriteLine("[5] Szukaj po cenie");
    Console.WriteLine("[6] Usuń produkt (po ID)"); // Zmiana opisu
    Console.WriteLine("[7] Zapisz zmiany");
    Console.WriteLine("[0] Wyjście");
    
    Console.Write("Wybór: ");
    var key = Console.ReadKey().KeyChar;
    Console.WriteLine();
    Console.WriteLine("------------------------------------------------");

    switch (key) //instrukcja warunkowa
    {
        case '1':
            WyswietlListe(serwis.PobierzWszystkie());
            break;
        case '2':
            DodajLaptopa(serwis);
            break;
        case '3':
            DodajTelefon(serwis);
            break;
        case '4':
            DodajPC(serwis);
            break;
        case '5':
            WyszukajCena(serwis);
            break;
        case '6':
            UsunProdukt(serwis); 
            break;
        case '7':
            serwis.ZapiszStan();
            break;
        case '0':
            serwis.ZapiszStan();
            run = false;
            break;
        default:
            Console.WriteLine("Nieprawidłowa opcja.");
            break;
    }

    if (run)// instrukcja warunkwa
    {
        Console.WriteLine("\nNaciśnij dowolny klawisz, aby wrócić do menu...");
        Console.ReadKey();
    }

} while (run);



void WyswietlListe(List<Urzadzenie> lista)
{
    Console.WriteLine("\nLista produktów:");
    if (!lista.Any())
    {
        Console.WriteLine("Magazyn jest pusty.");
        return;
    }
    foreach (var item in lista)// Petla-foreach
    {
        Console.WriteLine(item.PobierzSzczegoly());
    }
}

void UsunProdukt(IMagazynService s)
{
    Console.WriteLine("Usuwanie produktu.");
    Console.Write("Podaj ID produktu do usunięcia: ");
    if (int.TryParse(Console.ReadLine(), out int id))
    {
        s.UsunUrzadzenie(id);
    }
    else
    {
        Console.WriteLine("Błąd: ID musi być liczbą całkowitą!");
    }
}

void DodajLaptopa(IMagazynService s)
{
    Console.WriteLine("Dodawanie Laptopa.");
    try {
        Console.Write("Model: "); string model = Console.ReadLine();
        Console.Write("Producent: "); string prod = Console.ReadLine();
        Console.Write("Procesor: "); string procesor = Console.ReadLine();
        Console.Write("Karta graficzna: "); string gpu = Console.ReadLine();
        
        Console.Write("Cena: "); 
        if (!decimal.TryParse(Console.ReadLine(), out decimal cena)) 
            throw new FormatException("Błędna cena!");
        
        s.DodajUrzadzenie(new Laptop(model, prod, procesor, gpu, cena));
    } 
    catch (Exception ex) { Console.WriteLine($"Błąd: {ex.Message}"); }
}

void DodajTelefon(IMagazynService s)
{
    Console.WriteLine("Dodawanie Telefonu.");
    try {
        Console.Write("Model: "); string model = Console.ReadLine();
        Console.Write("Producent: "); string prod = Console.ReadLine();
        
        Console.Write("Pamięć (GB): "); 
        if (!int.TryParse(Console.ReadLine(), out int pamiec))
             throw new FormatException("Błędna pamięć!");

        Console.Write("Cena: "); 
        if (!decimal.TryParse(Console.ReadLine(), out decimal cena)) 
            throw new FormatException("Błędna cena!");

        s.DodajUrzadzenie(new Telefon(model, prod, pamiec, cena));
    } 
    catch (Exception ex) { Console.WriteLine($"Błąd: {ex.Message}"); }
}

void DodajPC(IMagazynService s)
{
    Console.WriteLine("Dodawanie PC.");
    try {
        Console.Write("Model: "); string model = Console.ReadLine();
        Console.Write("Producent: "); string prod = Console.ReadLine();
        Console.Write("Procesor: "); string procesor = Console.ReadLine();
        Console.Write("Karta graficzna: "); string gpu = Console.ReadLine();

        Console.Write("Cena: "); 
        if (!decimal.TryParse(Console.ReadLine(), out decimal cena)) 
            throw new FormatException("Błędna cena!");

        s.DodajUrzadzenie(new KomputerStacjonarny(model, prod, procesor, gpu, cena));
    } 
    catch (Exception ex) { Console.WriteLine($"Błąd: {ex.Message}"); }
}

void WyszukajCena(IMagazynService s)
{
    try {
        Console.WriteLine("Podaj zakres cen.");
        Console.Write("Min: "); decimal min = decimal.Parse(Console.ReadLine());
        Console.Write("Max: "); decimal max = decimal.Parse(Console.ReadLine());
        
        var wyniki = s.SzukajPoCenie(min, max);
        WyswietlListe(wyniki);
    } catch { Console.WriteLine("Błąd: Cena musi być liczbą."); }
}