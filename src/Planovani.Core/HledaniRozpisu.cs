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
    private ulong[] _cisla;
        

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
        _cisla = new ulong[pocetLekaru];
        ulong cislo = 1;
        
        for (int i = 0; i < pocetLekaru; i++)
        {
            _maximum[i] = sluzby.Count;
            _cisla[i] = cislo;
            cislo *= 2;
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

        VyberLekare(poradi, _sluzby[poradi].PocetLekaru, 0);
    }

    private bool MaVolno(int poradi, ulong cislo)
    {
        if (poradi == 0)
        {
            return true;
        }

        if ((_rozpis[poradi - 1] & cislo) == 0)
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

    private void VyberLekare(int poradi, int zbyva, int prvni)
    {
        if (zbyva == 0)
        {
            Obsad(poradi + 1);
            return;
        }
        for (int i = prvni; i < _cisla.Length; i++)
        {
            bool smi;
            if ((_sluzby[poradi].Dostupni & _cisla[i]) != 0)
            {
                smi = true;
            }
            else
            {
                smi = false;
            }

            if (smi && MaVolno(poradi, _cisla[i]) && _odslouzeno[i] < _maximum[i])
            {
                _rozpis[poradi] += _cisla[i];
                _odslouzeno[i]++;
                VyberLekare(poradi, zbyva -1, i + 1);
                _odslouzeno[i]--;
                _rozpis[poradi] -= _cisla[i];
            }
        }
    }
}