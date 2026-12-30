namespace Planovani.Core;

public class HledaniRozpisu
{
    private List<Sluzba> _sluzby;
    private ulong[] _rozpis;
    private long _pocetRozpisu;
    private bool _poNocniVolno = false;

    public long PocetRozpisu
    {
        get => _pocetRozpisu;
    }

    public HledaniRozpisu(Oddeleni oddeleni, List<Sluzba> sluzby)
    {
        _sluzby = sluzby;
        _rozpis = new ulong[sluzby.Count];
        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            if (pravidlo.Typ == "po_nocni_volno")
            {
                _poNocniVolno = true;
            }
        }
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
                if (MaVolno(poradi, cislo))
                {
                    _rozpis[poradi] = cislo;
                    Obsad(poradi + 1);
                }
            }
        }
    }

    private bool MaVolno(int poradi, ulong cislo)
    {
        if (poradi == 0)
        {
            return true;
        }

        if (_rozpis[poradi - 1] != cislo)
        {
            return true;
        }

        if (_sluzby[poradi].Nocni)
        {
            return false;
        }

        return !_poNocniVolno;
    }
}