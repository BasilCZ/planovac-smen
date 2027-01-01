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
    private List<Pravidlo> _pravidla;
    private ulong[] _skupiny;
    private ulong[] _kolegove;
    private int _hloubka = -1;
    private List<ulong[]> _ulohy = new();
    private Rizeni _rizeni;
    private Vysledky _vysledky;
        

    public long PocetRozpisu
    {
        get => Interlocked.Read(ref _pocetRozpisu);
    }

    public HledaniRozpisu(Oddeleni oddeleni, List<Sluzba> sluzby, Rizeni rizeni, Vysledky vysledky)
    {
        _vysledky = vysledky;
        _sluzby = sluzby;
        _rozpis = new ulong[sluzby.Count];
        _rizeni = rizeni;
        foreach (Pravidlo pravidlo in oddeleni.Pravidla)
        {
            if (pravidlo.Typ == TypPravidla.PoNocniVolno)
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
                    if (pravidlo.Typ == TypPravidla.Minimum)
                    {
                        _minimum[i] = pravidlo.Pocet;
                    }

                    if (pravidlo.Typ == TypPravidla.Maximum)
                    {
                        _maximum[i] = pravidlo.Pocet;
                    }
                }
            }
        }

        _pravidla = oddeleni.Pravidla;
        _skupiny = new ulong[_pravidla.Count];
        _kolegove = new ulong[_pravidla.Count];
        for (int i = 0; i < _pravidla.Count; i++)
        {
            for (int j = 0; j < pocetLekaru; j++)
            {
                Lekar lekar = oddeleni.Lekari[j];
                if (_pravidla[i].Lekari.Contains(lekar.Jmeno) || lekar.Kvalifikace.Contains(_pravidla[i].Kvalifikace))
                {
                    _skupiny[i] += _cisla[j];
                }

                if (_pravidla[i].Kolegove.Contains(lekar.Jmeno))
                {
                    _kolegove[i] += _cisla[j];
                }
            }
        }
    }

    public void Obsad(int poradi)
    {
        if (!_rizeni.SmiPokracovat())
        {
            return;
        }
        if (poradi == _hloubka)
        {
            _ulohy.Add((ulong[]) _rozpis.Clone());
            return;
        }
        if (poradi == _sluzby.Count)
        {
            if (MaMinimum() && _rizeni.ZapocitejRozpis())
            {
                _pocetRozpisu++;
                _vysledky.Pridej(_rozpis);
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
            if (JeSluzbaPlatna(poradi))
            {
                Obsad(poradi + 1);
            }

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

    private int SpocitejLekare(ulong skupina)
    {
        int pocet = 0;
        foreach (ulong cislo in _cisla)
        {
            if ((skupina & cislo) != 0)
            {
                pocet++;
            }
        }

        return pocet;
    }

    private bool JeSluzbaPlatna(int poradi)
    {
        for (int i = 0; i < _pravidla.Count; i++)
        {
            int pocet = SpocitejLekare(_rozpis[poradi] & _skupiny[i]);
            if (_pravidla[i].Typ == TypPravidla.Kvalifikace && pocet < _pravidla[i].Pocet)
            {
                return false;
            }

            if (_pravidla[i].Typ == TypPravidla.NesmiSpolu && pocet > 1)
            {
                return false;
            }

            if (_pravidla[i].Typ == TypPravidla.JenS && pocet > 0 && (_rozpis[poradi] & _kolegove[i]) == 0)
            {
                return false;
            }

            if (_pravidla[i].Typ == TypPravidla.NeDveNoci && _sluzby[poradi].Nocni && poradi >= 2)
            {
                if ((_rozpis[poradi] & _rozpis[poradi - 2] & _skupiny[i]) != 0)
                {
                    return false;
                }
            }
        }

        return true;
    }

    public List<ulong[]> VytvorUlohy(int hloubka)
    {
        _hloubka = hloubka;
        Obsad(0);
        _hloubka = -1;
        return _ulohy;
    }

    public void VyresUlohu(ulong[] uloha, int hloubka)
    {
        for (int i = 0; i < _rozpis.Length; i++)
        {
            _rozpis[i] = uloha[i];
        }

        for (int i = 0; i < _cisla.Length; i++)
        {
            _odslouzeno[i] = 0;
            for (int j = 0; j < hloubka; j++)
            {
                if ((_rozpis[j] & _cisla[i]) != 0)
                {
                    _odslouzeno[i]++;
                }
            }
        }
        Obsad(hloubka);
    }
}