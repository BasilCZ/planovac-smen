// Vytvoření služeb (Ondřej Kučera, C4c)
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

        for (int i = 0; i < oddeleni.PocetDni; i++)
        {
            Sluzba denniSluzba = new Sluzba(i, false, ZjistiPocet(oddeleni, i, false), vsichni);
            Sluzba nocniSluzba = new Sluzba(i, true, ZjistiPocet(oddeleni, i, true), vsichni);
            OdeberNedostupne(oddeleni, denniSluzba);
            OdeberNedostupne(oddeleni, nocniSluzba);
            seznamSluzeb.Add(denniSluzba);
            seznamSluzeb.Add(nocniSluzba);
        }

        return seznamSluzeb;
    }

    public static bool Plati(Oddeleni oddeleni, Pravidlo pravidlo, int den, bool nocni)
    {
        if (pravidlo.Sluzba != "" && pravidlo.Sluzba != ZjistiTyp(nocni))
        {
            return false;
        }

        if (pravidlo.Dny.Count > 0 && !pravidlo.Dny.Contains(ZjistiDen(oddeleni, den)))
        {
            return false;
        }

        if (pravidlo.ZacinaDnem > 0 && den + 1 < pravidlo.ZacinaDnem)
        {
            return false;
        }

        if (pravidlo.KonciDnem > 0 && den + 1 > pravidlo.KonciDnem)
        {
            return false;
        }

        return true;
    }

    private static int ZjistiPocet(Oddeleni oddeleni, int den, bool nocni)
    {
        int pocet = 0;
        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            if (pravidlo.Typ == TypPravidla.Obsazeni && Plati(oddeleni, pravidlo, den, nocni))
            {
                pocet = pravidlo.Pocet;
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
        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            if (pravidlo.Typ == TypPravidla.Nemuze && Plati(oddeleni, pravidlo, sluzba.Den, sluzba.Nocni))
            {
                ulong cisloLekare = 1;
                foreach (Lekar lekar in oddeleni.Lekari)
                {
                    if (pravidlo.Lekari.Contains(lekar.Jmeno) && (sluzba.Dostupni & cisloLekare) != 0)
                    {
                        sluzba.Dostupni -= cisloLekare;
                    }

                    cisloLekare *= 2;
                }
            }
        }
    }
}