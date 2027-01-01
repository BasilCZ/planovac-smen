// Koho jde zastoupit (Ondřej Kučera, C4c)
namespace Planovani.Core;

public static class Zastupitelnost
{
    public static string Proved(Oddeleni oddeleni, Zaznam zaznam)
    {
        string text = "";
        foreach (Lekar chybejici in oddeleni.Lekari)
        {
            List<Lekar> ostatni = new List<Lekar>();
            foreach (Lekar lekar in oddeleni.Lekari)
            {
                if (lekar != chybejici)
                {
                    ostatni.Add(lekar);
                }
            }

            Oddeleni zbytek = new Oddeleni();
            zbytek.Zacatek = oddeleni.Zacatek;
            zbytek.PocetDni = oddeleni.PocetDni;
            zbytek.Lekari = ostatni;
            zbytek.Pravidla = oddeleni.Pravidla;
            
            zaznam.Zapis($"výpadek {chybejici.Jmeno}", 0, 0);
            ParalelniHledani hledani = new ParalelniHledani(zbytek, 1, 5, zaznam);
            hledani.Spust(Environment.ProcessorCount);
            hledani.Pockej();

            string vysledek;
            if (hledani.PocetRozpisu > 0)
            {
                vysledek = "jde zastoupit";
            } else if (hledani.Preruseno)
            {
                vysledek = "nerozhodnuto do 5 sekund";
            }
            else
            {
                vysledek = "NEJDE ZASTOUPIT, rozpis neexistuje";
            }
            
            text += $"{chybejici.Jmeno.PadRight(12)} {vysledek}\n";
        }

        return text;
    }
}