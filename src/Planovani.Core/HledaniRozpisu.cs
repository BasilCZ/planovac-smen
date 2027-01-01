// Hledání rozpisů (Ondřej Kučera, C4c)
namespace Planovani.Core;

public class HledaniRozpisu
{
    private List<Sluzba> _sluzby;
    private ulong[] _rozpis;
    private long _pocetRozpisu;
    private bool _poNocniVolno = false;
    private ulong[] _cisla;
    private List<Pravidlo> _pravidla;
    private ulong[] _skupiny;
    private ulong[] _kolegove;
    private int _hloubka = -1;
    private List<ulong[]> _ulohy = new();
    private Rizeni _rizeni;
    private Vysledky _vysledky;
    private bool[,] _plati;
    private int[] _posledni;
    private long _vyzkouseno;

    public long PocetRozpisu
    {
        get => Interlocked.Read(ref _pocetRozpisu);
    }

    public long Vyzkouseno
    {
        get => Interlocked.Read(ref _vyzkouseno);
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
        _cisla = new ulong[pocetLekaru];
        ulong cislo = 1;
        for (int i = 0; i < pocetLekaru; i++)
        {
            _cisla[i] = cislo;
            cislo *= 2;
        }

        _pravidla = oddeleni.Pravidla;
        _skupiny = new ulong[_pravidla.Count];
        _kolegove = new ulong[_pravidla.Count];
        _plati = new bool[_pravidla.Count, sluzby.Count];
        _posledni = new int[_pravidla.Count];
        for (int i = 0; i < _pravidla.Count; i++)
        {
            bool proVsechny = _pravidla[i].Lekari.Count == 0 && _pravidla[i].Kvalifikace == "";
            for (int j = 0; j < pocetLekaru; j++)
            {
                Lekar lekar = oddeleni.Lekari[j];
                if (proVsechny || _pravidla[i].Lekari.Contains(lekar.Jmeno) || lekar.Kvalifikace.Contains(_pravidla[i].Kvalifikace))
                {
                    _skupiny[i] += _cisla[j];
                }

                if (_pravidla[i].Kolegove.Contains(lekar.Jmeno))
                {
                    _kolegove[i] += _cisla[j];
                }
            }

            _posledni[i] = -1;
            for (int j = 0; j < sluzby.Count; j++)
            {
                _plati[i, j] = PripravaSluzeb.Plati(oddeleni, _pravidla[i], sluzby[j].Den, sluzby[j].Nocni);
                if (_plati[i, j])
                {
                    _posledni[i] = j;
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
            if (_rizeni.ZapocitejRozpis())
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

    private int Odslouzil(int pravidlo, ulong cislo, int poradi)
    {
        int pocet = 0;
        for (int i = 0; i <= poradi; i++)
        {
            if (_plati[pravidlo, i] && (_rozpis[i] & cislo) != 0)
            {
                pocet++;
            }
        }

        return pocet;
    }

    private bool JePocetVPoradku(int pravidlo, int poradi)
    {
        foreach (ulong cislo in _cisla)
        {
            if ((_skupiny[pravidlo] & cislo) != 0)
            {
                int pocet = Odslouzil(pravidlo, cislo, poradi);
                if (_pravidla[pravidlo].Typ == TypPravidla.Maximum && pocet > _pravidla[pravidlo].Pocet)
                {
                    return false;
                }

                if (_pravidla[pravidlo].Typ == TypPravidla.Minimum && poradi == _posledni[pravidlo] && pocet < _pravidla[pravidlo].Pocet)
                {
                    return false;
                }
            }
        }

        return true;
    }

    private bool JeMocVKuse(int pravidlo, int poradi)
    {
        ulong slouzi = _rozpis[poradi] & _skupiny[pravidlo];
        int den = _sluzby[poradi].Den;
        for (int i = 1; i <= _pravidla[pravidlo].Pocet; i++)
        {
            if (den - i < 0)
            {
                return false;
            }

            int denni = (den - i) * 2;
            slouzi &= _rozpis[denni] | _rozpis[denni + 1];
        }

        return slouzi != 0;
    }

    private void VyberLekare(int poradi, int zbyva, int prvni)
    {
        if (zbyva == 0)
        {
            _vyzkouseno++;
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

            if (smi && MaVolno(poradi, _cisla[i]))
            {
                _rozpis[poradi] += _cisla[i];
                VyberLekare(poradi, zbyva - 1, i + 1);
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
            if (!_plati[i, poradi])
            {
                continue;
            }

            if (_pravidla[i].Typ == TypPravidla.Minimum || _pravidla[i].Typ == TypPravidla.Maximum)
            {
                if (!JePocetVPoradku(i, poradi))
                {
                    return false;
                }
            }

            if (_pravidla[i].Typ == TypPravidla.MaximumVKuse && JeMocVKuse(i, poradi))
            {
                return false;
            }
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
        _ulohy = new List<ulong[]>();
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
        
        Obsad(hloubka);
    }
}