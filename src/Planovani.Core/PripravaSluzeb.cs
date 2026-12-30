namespace Planovani.Core;

public static class PripravaSluzeb
{
    public static List<Sluzba> Vytvor(Oddeleni oddeleni)
    {
        List<Sluzba> seznamSluzeb = new();
        for (int i = 0; i < oddeleni.PocetDni; i++)
        {
            Sluzba denniSluzba = new Sluzba(i, false);
            Sluzba nocniSluzba = new Sluzba(i, true);
            seznamSluzeb.Add(denniSluzba);
            seznamSluzeb.Add(nocniSluzba);
        }
        return seznamSluzeb;
    }
}