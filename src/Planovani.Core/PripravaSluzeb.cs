namespace Planovani.Core;

public static class PripravaSluzeb
{
    public static List<Sluzba> Vytvor(Oddeleni oddeleni)
    {
        List<Sluzba> seznamSluzeb = new();
        ulong vsichni = 0;
        ulong cisloLekare = 1;
        foreach (Lekar lekar in oddeleni.Lekari)
        {
            vsichni = vsichni + cisloLekare;
            cisloLekare = cisloLekare * 2;
        }
        int pocetDenni = ZjistiPocet(oddeleni, false);
        int pocetNoci = ZjistiPocet(oddeleni, true);
        for (int i = 0; i < oddeleni.PocetDni; i++)
        {
            Sluzba denniSluzba = new Sluzba(i, false, pocetDenni, vsichni);
            Sluzba nocniSluzba = new Sluzba(i, true, pocetNoci, vsichni);
            seznamSluzeb.Add(denniSluzba);
            seznamSluzeb.Add(nocniSluzba);
        }
        return seznamSluzeb;
    }

    private static int ZjistiPocet(Oddeleni oddeleni, bool nocni)
    {
        int pocet = 0;
        string typSluzby;
        if (nocni)
        {
            typSluzby = "nocni";
        }
        else
        {
            typSluzby = "denni";
        }
        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            if (pravidlo.Typ == "obsazeni")
            {
                if (pravidlo.Sluzba == typSluzby || pravidlo.Sluzba == "")
                {
                    pocet =  pravidlo.Pocet;
                }
            }
        }

        return pocet;
    }
}