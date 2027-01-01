// Příkazy a výpis do konzole (Ondřej Kučera, C4c)
using System.Text;
using System.Text.Json;
using Planovani.Core;


Console.OutputEncoding = Encoding.UTF8;
Thread.CurrentThread.Name = "Hlavní";
Zaznam zaznam = new Zaznam();
zaznam.Zapis("spuštění aplikace", 0, 0);
Oddeleni oddeleni = new Oddeleni();
int vlakna = Environment.ProcessorCount;
ParalelniHledani? hledani = null;
bool konec = false;
int limit = 0;
int sekundy = 0;

Console.WriteLine("Příkazy: nacti SOUBOR, vlakna N, start, pauza, pokracuj, stop, stav, vse, limit N, timeout X, ukaz N, uloz, vypadek, konec");
Timer titulek = new Timer(nic =>
{
    ParalelniHledani? aktualni = hledani;
    if (aktualni == null)
    {
        Console.Title = "Plánovač směn lékařů";
    }
    else
    {
        Console.Title = aktualni.Prubeh();
    }
}, null, 0, 100);
while (!konec)
{
    Console.Write("> ");
    string[] casti = (Console.ReadLine() ?? "konec").Split(' ');
    switch (casti[0])
    {
        case "start":
            if (oddeleni.Lekari.Count == 0)
            {
                Console.WriteLine("Nejdřív načti oddělení, např. nacti vu3");
                break;
            }
            hledani?.Zastav();
            ParalelniHledani nove = new ParalelniHledani(oddeleni, limit, sekundy, zaznam);
            nove.Spust(vlakna);
            hledani = nove;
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
            int novyLimit = NactiCislo(casti);
            if (novyLimit > 0)
            {
                limit = novyLimit;
                sekundy = 0;
            }
            break;
        case "timeout":
            int noveSekundy = NactiCislo(casti);
            if (noveSekundy > 3600)
            {
                Console.WriteLine("Nejvíc jde zadat 3600 sekund (hodina)");
            } else if (noveSekundy > 0)
            {
                sekundy = noveSekundy;
                limit = 0;
            }
            break;
        case "ukaz":
            if (hledani == null)
            {
                Console.WriteLine("Nejdřív spusť výpočet příkazem start");
                break;
            }

            int cisloRozpisu = NactiCislo(casti);
            if (cisloRozpisu > 0)
            {
                VypisBarevne(hledani.VypisRozpis(cisloRozpisu));
            }

            break;
        case "uloz":
            if (hledani != null)
            {
                Console.WriteLine($"Uloženo rozpisů: {hledani.UlozRozpisy("rozpisy.txt")}");
            }

            break;
        case "vypadek":
            if (oddeleni.Lekari.Count == 0)
            {
                Console.WriteLine("Nejdřív načti oddělení, např. nacti vu3");
                break;
            }
            hledani?.Zastav();
            Console.Write(Zastupitelnost.Proved(oddeleni,zaznam));
            break;
        case "nacti":
            if (casti.Length != 2)
            {
                Console.WriteLine("Napiš i název souboru ze složky config, např nacti vu3");
                break;
            }

            try
            {
                string cesta = $"config/{casti[1].Replace(".json", "")}.json";
                oddeleni = NacitaniOddeleni.Nacti(cesta);
                hledani?.Zastav();
                hledani = null;
                zaznam.Zapis($"načten {cesta}", 0, 0);
                Console.WriteLine(
                    $"Načteno: {oddeleni.Lekari.Count} lékařů, {oddeleni.PocetDni} dní, {oddeleni.Pravidla.Count} pravidel");

            }
            catch (JsonException e)
            {
                Console.WriteLine($"Soubor je špatně zapsaný, podívej se na řádek {e.LineNumber + 1} nebo těsně nad něj");
            }
            catch (Exception e)
            {
                Console.WriteLine($"Nenačteno. {e.Message}");
            }

            break;
        case "vlakna":
            int novaVlakna = NactiCislo(casti);
            if (novaVlakna > Environment.ProcessorCount)
            {
                Console.WriteLine($"Tento počítač zvládne naráz nejvýš {Environment.ProcessorCount} vláken");
            } else if (novaVlakna > 0)
            {
                vlakna = novaVlakna;
            }

            break;
        default:
            Console.WriteLine("Neznámý příkaz");
            break;
    }
}
titulek.Dispose();

static int NactiCislo(string[] casti)
{
    if (casti.Length == 2 && int.TryParse(casti[1], out int cislo) && cislo > 0)
    {
        return cislo;
    }
    Console.WriteLine("Zadej kladné celé číslo, např. limit 5");
    return 0;
}

static void VypisBarevne(string text)
{
    foreach (string radek in text.Split("\n"))
    {
        if (radek.Contains(" den"))
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        } else if (radek.Contains(" noc"))
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
        }
        
        Console.WriteLine(radek);
        Console.ResetColor();
    }
}