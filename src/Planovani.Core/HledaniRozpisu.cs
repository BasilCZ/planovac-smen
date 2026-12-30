namespace Planovani.Core;

public class HledaniRozpisu
{
    private List<Sluzba> _sluzby;
    private ulong[] _rozpis;
    private long _pocetRozpisu;
    private bool _poNocniVolno = false;
    private int[] _odslouzeno;
    private int[] _minimum;
    private int[] _maximum;
        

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

        int pocetLekaru = oddeleni.Lekari.Count;
        _odslouzeno = new int[pocetLekaru];
        _minimum = new int[pocetLekaru];
        _maximum = new int[pocetLekaru];

        for (int i = 0; i < pocetLekaru; i++)
        {
            _maximum[i] = sluzby.Count;
            foreach (Pravidlo pravidlo in oddeleni.Pravidla)
            {
                if (pravidlo.Lekari.Contains(oddeleni.Lekari[i].Jmeno))
                {
                    if (pravidlo.Typ == "minimum")
                    {
                        _minimum[i] = pravidlo.Pocet;
                    }

                    if (pravidlo.Typ == "maximum")
                    {
                        _maximum[i] = pravidlo.Pocet;
                    }
                }
            }
        }
    }

    public void Obsad(int poradi)
    {
        if (poradi == _sluzby.Count)
        {
            if (MaMinimum())
            {
                _pocetRozpisu++;
            }
            return;
        }

        Sluzba sluzba = _sluzby[poradi];
        int lekar = 0;
        for (ulong cislo = 1; cislo <= sluzba.Dostupni; cislo = cislo * 2)
        {
            if ((sluzba.Dostupni & cislo) != 0)
            {
                if (MaVolno(poradi, cislo) && _odslouzeno[lekar] < _maximum[lekar])
                {
                    _rozpis[poradi] = cislo;
                    _odslouzeno[lekar]++;
                    Obsad(poradi + 1);
                    _odslouzeno[lekar]--;
                }
            }
            lekar++;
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

    private bool MaMinimum()
    {
        for (int i = 0; i < _odslouzeno.Length; i++)
        {
            if (_odslouzeno[i] < _minimum[i])
            {
                return false;
            }
        }

        return true;
    }
}