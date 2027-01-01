using Planovani.Core;

Thread.CurrentThread.Name = "Hlavní";
Zaznam zaznam = new Zaznam();
zaznam.Zapis("spuštění aplikace", 0, 0);
Oddeleni oddeleni = NacitaniOddeleni.Nacti("config/vypadek.json");
ParalelniHledani? hledani = null;
bool konec = false;
int limit = 0;
int sekundy = 0;

Console.WriteLine("Příkazy: start, pauza, pokracuj, stop, stav, vse, limit N, timeout X, ukaz N, uloz, vypadek, konec");
while (!konec)
{
    Console.Write("> ");
    string[] casti = (Console.ReadLine() ?? "konec").Split(' ');
    switch (casti[0])
    {
        case "start":
            hledani?.Zastav();
            hledani = new ParalelniHledani(oddeleni, limit, sekundy, zaznam);
            hledani.Spust(8);
            break;
        case "pauza":
            hledani?.Pozastav();
            Console.Write(hledani?.Stav());
            break;
        case "pokracuj":
            hledani?.Pokracuj();
            break;
        case "stop":
            if (hledani != null)
            {
                hledani.Zastav();
                Console.WriteLine($"Nalezeno rozpisů: {hledani.PocetRozpisu}");
            }
            break;
        case "konec":
            hledani?.Zastav();
            konec = true;
            break;
        case "stav":
            Console.Write(hledani?.Stav());
            break;
        case "vse":
            limit = 0;
            sekundy = 0;
            break;
        case "limit":
            limit = NactiCislo(casti);
            sekundy = 0;
            break;
        case "timeout":
            sekundy = NactiCislo(casti);
            limit = 0;
            break;
        case "ukaz":
            Console.WriteLine(hledani?.VypisRozpis(NactiCislo(casti)));
            break;
        case "uloz":
            if (hledani != null)
            {
                Console.WriteLine($"Uloženo rozpisů: {hledani.UlozRozpisy("rozpisy.txt")}");
            }

            break;
        case "vypadek":
            hledani?.Zastav();
            Console.Write(Zastupitelnost.Proved(oddeleni,zaznam));
            break;
        default:
            Console.WriteLine("Neznámý příkaz");
            break;
    }
}

static int NactiCislo(string[] casti)
{
    if (casti.Length == 2 && int.TryParse(casti[1], out int cislo) && cislo > 0)
    {
        return cislo;
    }
    Console.WriteLine("Zadej kladné celé číslo, např. limit 5");
    return 0;
}