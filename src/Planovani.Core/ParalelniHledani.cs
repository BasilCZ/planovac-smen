// Vlákna a rozdělení práce (Ondřej Kučera, C4c)
using System.Diagnostics;

namespace Planovani.Core;

public class ParalelniHledani
{
    private Oddeleni _oddeleni;
    private List<Sluzba> _sluzby;
    private List<ulong[]> _ulohy;
    private int _hloubka;
    private int _posledniUloha = -1;
    private Rizeni _rizeni;
    private Thread[] _vlakna = [];
    private HledaniRozpisu[] _hledani = [];
    private int[] _uloha = [];
    private Vysledky _vysledky;
    private Zaznam _zaznam;
    private int _hotovo;
    private Stopwatch _cas = new Stopwatch();

    public long PocetRozpisu
    {
        get
        {
            long soucet = 0;
            foreach (HledaniRozpisu hledani in _hledani)
            {
                soucet += hledani.PocetRozpisu;
            }

            return soucet;
        }
    }

    public ParalelniHledani(Oddeleni oddeleni, long limit, int sekundy, Zaznam zaznam)
    {
        _zaznam = zaznam;
        _rizeni = new Rizeni(limit, sekundy);
        _oddeleni = oddeleni;
        _sluzby = PripravaSluzeb.Vytvor(oddeleni);
        _vysledky = new Vysledky(oddeleni, _sluzby);
        HledaniRozpisu hledani = new HledaniRozpisu(_oddeleni, _sluzby, _rizeni, _vysledky);
        _hloubka = 1;
        _ulohy = hledani.VytvorUlohy(_hloubka);
        while (_ulohy.Count < 100 && _hloubka < _sluzby.Count)
        {
            _hloubka++;
            _ulohy = hledani.VytvorUlohy(_hloubka);
        }
    }

    private void Pracuj(int index)
    {
        try
        {
            int cislo = Interlocked.Increment(ref _posledniUloha);
            while (cislo < _ulohy.Count && _rizeni.SmiPokracovat())
            {
                _uloha[index] = cislo + 1;
                _zaznam.Zapis("start", cislo + 1, 0);
                long predtim = _hledani[index].PocetRozpisu;
                _hledani[index].VyresUlohu(_ulohy[cislo], _hloubka);
                if (!_rizeni.Zastaveno)
                {
                    Interlocked.Increment(ref _hotovo);
                }

                _zaznam.Zapis("hotovo", cislo + 1, _hledani[index].PocetRozpisu - predtim);
                cislo = Interlocked.Increment(ref _posledniUloha);
            }
            _zaznam.Zapis("konec vlákna", 0, _hledani[index].PocetRozpisu);
        }
        catch (Exception e)
        {
            _zaznam.Zapis($"chyba {e.Message}", _uloha[index], 0);
        }
        _uloha[index] = 0;
    }
    
    public void Spust(int pocetVlaken)
    {
        _zaznam.Zapis("spuštění", _ulohy.Count, 0);
        _rizeni.SpustOdpocet();
        _cas.Start();
        _vlakna = new Thread[pocetVlaken];
        _hledani = new HledaniRozpisu[pocetVlaken];
        _uloha = new int[pocetVlaken];
        for (int i = 0; i < pocetVlaken; i++)
        {
            _hledani[i] = new HledaniRozpisu(_oddeleni, _sluzby, _rizeni, _vysledky);
        }

        for (int i = 0; i < pocetVlaken; i++)
        {
            int index = i;
            _vlakna[i] = new Thread(() => Pracuj(index));
            _vlakna[i].IsBackground = true;
            _vlakna[i].Name = $"Vlákno {i + 1}";
            _vlakna[i].Start();
        }
    }

    public void Pozastav()
    {
        _cas.Stop();
        _rizeni.Pozastav();
        _zaznam.Zapis("pauza", 0, PocetRozpisu);
    }

    public void Pokracuj()
    {
        _rizeni.Pokracuj();
        _cas.Start();
        _zaznam.Zapis("pokračování", 0, PocetRozpisu);
    }

    public void Zastav()
    {
        _rizeni.Zastav();
        foreach (Thread vlakno in _vlakna)
        {
            vlakno.Join();
        }
        _zaznam.Zapis("zastavení", 0, PocetRozpisu);
    }

    private string ZjistiStav()
    {
        string stav = "neběží";
        foreach (Thread vlakno in _vlakna)
        {
            if (vlakno.IsAlive)
            {
                stav = "běží";
            }
        }

        if (stav == "běží" && _rizeni.Pozastaveno)
        {
            stav = "pozastaveno";
        }

        if (stav == "neběží" && _vlakna.Length > 0)
        {
            if (_rizeni.Zastaveno)
            {
                stav = "zastaveno";
            }
            else if (PocetRozpisu == 0)
            {
                stav = "hotovo, přípustný rozpis neexistuje";
            }
            else
            {
                stav = "hotovo";
            }
        }

        return stav;
    }

    public string Prubeh()
    {
        string stav = ZjistiStav();
        if (stav != "běží" && stav != "pozastaveno")
        {
            _cas.Stop();
        }

        int procenta = 100;
        if (_ulohy.Count > 0)
        {
            procenta = _hotovo * 100 / _ulohy.Count;
        }

        return $"{procenta} % | {stav} | vyzkoušeno: {Vyzkouseno:N0} | nalezeno: {PocetRozpisu:N0} | {_cas.Elapsed.TotalSeconds:N0} s";
    }

    public string Stav()
    {
        string stav = ZjistiStav();
        int rozdano = Math.Min(_posledniUloha + 1, _ulohy.Count);
        string text = $"Stav: {stav}, rozpisů: {PocetRozpisu:N0}, rozdáno úloh: {rozdano} z {_ulohy.Count}\n";
        for (int i = 0; i < _vlakna.Length; i++)
        {
            string prace = "nepracuje";
            if (_uloha[i] > 0)
            {
                prace = $"úloha {_uloha[i]}";
            }

            text += $" Vlákno {i + 1}: {prace}, rozpisů: {_hledani[i].PocetRozpisu:N0}\n";
        }

        return text;
    }

    public string VypisRozpis(int cislo)
    {
        return _vysledky.Vypis(cislo);
    }

    public int UlozRozpisy(string cesta)
    {
        return _vysledky.Uloz(cesta);
    }

    public bool Preruseno
    {
        get
        {
            return _rizeni.Zastaveno;
        }
    }

    public void Pockej()
    {
        foreach (Thread vlakno in _vlakna)
        {
            vlakno.Join();
        }
    }
    
    public long Vyzkouseno
    {
        get
        {
            long soucet = 0;
            foreach (HledaniRozpisu hledani in _hledani)
            {
                soucet += hledani.Vyzkouseno;
            }

            return soucet;
        }
    }
}