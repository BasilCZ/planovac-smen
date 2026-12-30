namespace Planovani.Core;

public class HledaniRozpisu
{
    private List<Sluzba> _sluzby;
    private ulong[] _rozpis;
    private long _pocetRozpisu;

    public long PocetRozpisu
    {
        get => _pocetRozpisu;
    }

    public HledaniRozpisu(List<Sluzba> sluzby)
    {
        _sluzby = sluzby;
        _rozpis = new ulong[sluzby.Count];
    }

    public void Obsad(int poradi)
    {
        if (poradi == _sluzby.Count)
        {
            _pocetRozpisu++;
            return;
        }

        Sluzba sluzba = _sluzby[poradi];
        for (ulong cislo = 1; cislo <= sluzba.Dostupni; cislo = cislo * 2)
        {
            if ((sluzba.Dostupni & cislo) != 0)
            {
                if (!sluzba.Nocni || _rozpis[poradi - 1] != cislo)
                {
                    _rozpis[poradi] = cislo;
                    Obsad(poradi + 1);
                }
            }
        }
    }
}