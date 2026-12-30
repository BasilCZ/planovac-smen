using System.Diagnostics;
using Planovani.Core;

Oddeleni oddeleni = NacitaniOddeleni.Nacti("config/vu3.json");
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

Stopwatch stopky = Stopwatch.StartNew();
HledaniRozpisu stary = new HledaniRozpisu(oddeleni, sluzby);
stary.Obsad(0);
Console.WriteLine($"Bez vláken: {stopky.ElapsedMilliseconds}, počet rozpisů: {stary.PocetRozpisu}");

int[] poctyVlaken = {1,2,4,8};
foreach (int pocetVlaken in poctyVlaken)
{
    stopky.Restart();
    ParalelniHledani nove = new ParalelniHledani(oddeleni);
    nove.Spust(pocetVlaken);
    Console.WriteLine($"Vlaken: {pocetVlaken}: čas je {stopky.ElapsedMilliseconds} a rozpisů je {nove.PocetRozpisu}");
}