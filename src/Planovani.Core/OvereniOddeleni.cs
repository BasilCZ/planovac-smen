// Kontrola zadání (Ondřej Kučera, C4c)
namespace Planovani.Core;

public static class OvereniOddeleni
{
    private static string[] _nazvyDnu = ["po", "ut", "st", "ct", "pa", "so", "ne"];

    private static string NajdiChybu(Pravidlo pravidlo, List<string> jmena)
    {
        if (pravidlo.Typ == TypPravidla.Nezadano)
        {
            return "chybí Typ";
        }

        foreach (string jmeno in pravidlo.Lekari)
        {
            if (!jmena.Contains(jmeno))
            {
                return $"{jmeno} není mezi lékaři oddělení";
            }
        }

        foreach (string jmeno in pravidlo.Kolegove)
        {
            if (!jmena.Contains(jmeno))
            {
                return $"{jmeno} není mezi lékaři oddělení";
            }
        }

        foreach (string den in pravidlo.Dny)
        {
            if (!_nazvyDnu.Contains(den))
            {
                return $"den \"{den}\" neexistuje, piš po, ut, st, ct, pa, so, ne";
            }
        }

        if (pravidlo.Sluzba != "" && pravidlo.Sluzba != "denni" && pravidlo.Sluzba != "nocni")
        {
            return $"služba \"{pravidlo.Sluzba}\" neexistuje, piš denni nebo nocni";
        }

        if (pravidlo.Pocet < 0)
        {
            return "Pocet nesmí být záporný";
        }

        if (pravidlo.Typ == TypPravidla.Obsazeni && pravidlo.Pocet == 0)
        {
            return "chybí Pocet";
        }

        if (pravidlo.Typ == TypPravidla.Kvalifikace && (pravidlo.Kvalifikace == "" || pravidlo.Pocet == 0))
        {
            return "chybí Kvalifikace nebo Pocet";
        }

        if (pravidlo.Typ == TypPravidla.JenS && pravidlo.Kolegove.Count == 0)
        {
            return "chybí Kolegove";
        }
        
        if (pravidlo.Typ == TypPravidla.MaximumVKuse && pravidlo.Pocet == 0)
        {
            return "chybí Pocet";
        }
        
        if ((pravidlo.Typ == TypPravidla.Nemuze || pravidlo.Typ == TypPravidla.NesmiSpolu) && pravidlo.Lekari.Count == 0)
        {
            return "chybí Lekari";
        }

        if (pravidlo.Typ == TypPravidla.PoNocniVolno && pravidlo.Lekari.Count > 0)
        {
            return "platí vždy pro všechny, Lekari tu nepiš";
        }

        if (pravidlo.ZacinaDnem < 0 || pravidlo.KonciDnem < 0)
        {
            return "čísla dnů začínají od 1";
        }

        if (pravidlo.KonciDnem > 0 && pravidlo.KonciDnem < pravidlo.ZacinaDnem)
        {
            return "KonciDnem je dřív než ZacinaDnem";
        }

        return "";
    }
    
    public static void Over(Oddeleni oddeleni)
    {
        if (oddeleni.PocetDni < 1 || oddeleni.PocetDni > 31)
        {
            throw new Exception("PocetDni musí být mezi 1 a 31");
        }

        if (oddeleni.Lekari.Count < 1 || oddeleni.Lekari.Count > 63)
        {
            throw new Exception("Lékařů musí být 1 až 63");
        }
        
        List<string> jmena = new List<string>();
        foreach (Lekar lekar in oddeleni.Lekari)
        {
            if (lekar.Jmeno == "")
            {
                throw new Exception("Některý lékař nemá jméno");
            }

            if (jmena.Contains(lekar.Jmeno))
            {
                throw new Exception($"Jméno {lekar.Jmeno} je v seznamu dvakrát");
            }
            
            jmena.Add(lekar.Jmeno);
        }

        for (int i = 0; i < oddeleni.Pravidla.Count; i++)
        {
            string chyba = NajdiChybu(oddeleni.Pravidla[i], jmena);
            if (chyba != "")
            {
                throw new Exception($"Pravidlo číslo {i + 1} ({oddeleni.Pravidla[i].Typ}): {chyba}");
            }
        }
    }
}