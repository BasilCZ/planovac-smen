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
            Sluzba denniSluzba = new Sluzba(i, false, vsichni);
            Sluzba nocniSluzba = new Sluzba(i, true, vsichni);
            seznamSluzeb.Add(denniSluzba);
            seznamSluzeb.Add(nocniSluzba);
        }
        return seznamSluzeb;
    }
}