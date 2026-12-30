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
            OdeberNedostupne(oddeleni, denniSluzba);
            OdeberNedostupne(oddeleni, nocniSluzba);
            seznamSluzeb.Add(denniSluzba);
            seznamSluzeb.Add(nocniSluzba);
        }
        return seznamSluzeb;
    }

    private static int ZjistiPocet(Oddeleni oddeleni, bool nocni)
    {
        int pocet = 0;
        string typSluzby = ZjistiTyp(nocni);
        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            if (pravidlo.Typ == TypPravidla.Obsazeni)
            {
                if (pravidlo.Sluzba == typSluzby || pravidlo.Sluzba == "")
                {
                    pocet =  pravidlo.Pocet;
                }
            }
        }

        return pocet;
    }
    
    private static string ZjistiDen(Oddeleni oddeleni, int den)
    {
        DateOnly datum = oddeleni.Zacatek.AddDays(den);
        switch (datum.DayOfWeek)
        {
            case DayOfWeek.Monday: return "po";
            case DayOfWeek.Tuesday: return "ut";
            case DayOfWeek.Wednesday: return "st";
            case DayOfWeek.Thursday: return "ct";
            case DayOfWeek.Friday: return "pa";
            case DayOfWeek.Saturday: return "so";
            default: return "ne";
        }
    }

    private static string ZjistiTyp(bool nocni)
    {
        if (nocni)
        {
            return "nocni";
        }
        else
        {
            return "denni";
        }
    }
    
    private static void OdeberNedostupne(Oddeleni oddeleni, Sluzba sluzba)
    {
        string typSluzby = ZjistiTyp(sluzba.Nocni);
        string den = ZjistiDen(oddeleni, sluzba.Den);

        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            bool sediSluzba;
            if (pravidlo.Sluzba == typSluzby || pravidlo.Sluzba == "")
            {
                sediSluzba = true;
            }
            else
            {
                sediSluzba = false;
            }

            bool sediDen;
            if (pravidlo.Dny.Contains(den) || pravidlo.Dny.Count == 0)
            {
                sediDen = true;
            }
            else
            {
                sediDen = false;
            }

            if (pravidlo.Typ == TypPravidla.Nemuze && sediSluzba && sediDen)
            {
                ulong cisloLekare = 1;
                foreach (Lekar lekar in oddeleni.Lekari)
                {
                    bool jeDostupny;
                    if ((sluzba.Dostupni & cisloLekare) != 0)
                    {
                        jeDostupny = true;
                    }
                    else
                    {
                        jeDostupny = false;
                    }

                    if (pravidlo.Lekari.Contains(lekar.Jmeno) && jeDostupny)
                    {
                        sluzba.Dostupni -= cisloLekare;
                    }

                    cisloLekare *= 2;
                }
            }
        }
    }
}