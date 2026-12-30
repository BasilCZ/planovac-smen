using Planovani.Core;

Oddeleni oddeleni = NacitaniOddeleni.Nacti("config/vt2.json");
Console.WriteLine(oddeleni.PocetDni);
Console.WriteLine(oddeleni.Pravidla.Count);
Console.WriteLine(oddeleni.Zacatek);

foreach (Lekar lekar in oddeleni.Lekari)
{
    Console.WriteLine(lekar.Jmeno);
    Console.WriteLine(lekar.Kvalifikace.Count);
}

List<Sluzba> sluzby = PripravaSluzeb.Vytvor(oddeleni);

foreach (Sluzba sluzba in sluzby)
{
    Console.WriteLine($"{sluzba.Den} {sluzba.Nocni} {sluzba.Dostupni} {sluzba.PocetLekaru}");
}

HledaniRozpisu hledani = new HledaniRozpisu(oddeleni, sluzby);
hledani.Obsad(0);
Console.WriteLine($"Počet rozpisů: {hledani.PocetRozpisu}");