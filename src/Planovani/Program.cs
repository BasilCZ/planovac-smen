using Planovani.Core;

Oddeleni oddeleni = NacitaniOddeleni.Nacti("config/vt2.json");
ParalelniHledani? hledani = null;
bool konec = false;

Console.WriteLine("Příkazy: start, pauza, pokracuj, stop, stav, konec");
while (!konec)
{
    Console.Write("> ");
    string prikaz = Console.ReadLine() ?? "konec";
    switch (prikaz)
    {
        case "start":
            hledani?.Zastav();
            hledani = new ParalelniHledani(oddeleni);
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
        default:
            Console.WriteLine("Neznámý příkaz");
            break;
    }
}