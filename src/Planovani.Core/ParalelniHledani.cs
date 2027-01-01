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

    public ParalelniHledani(Oddeleni oddeleni, long limit, int sekundy)
    {
        _rizeni = new Rizeni(limit, sekundy);
        _oddeleni = oddeleni;
        _sluzby = PripravaSluzeb.Vytvor(oddeleni);
        _vysledky = new Vysledky(oddeleni, _sluzby);
        _hloubka = Math.Min(4, _sluzby.Count);
        HledaniRozpisu hledani = new HledaniRozpisu(_oddeleni, _sluzby, _rizeni, _vysledky);
        _ulohy = hledani.VytvorUlohy(_hloubka);
    }

    private void Pracuj(int index)
    {
        int cislo = Interlocked.Increment(ref _posledniUloha);
        while (cislo < _ulohy.Count && _rizeni.SmiPokracovat())
        {
            _uloha[index] = cislo + 1;
            _hledani[index].VyresUlohu(_ulohy[cislo], _hloubka);
            cislo = Interlocked.Increment(ref _posledniUloha);
        }

        _uloha[index] = 0;
    }
    
    public void Spust(int pocetVlaken)
    {
        _rizeni.SpustOdpocet();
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
            _vlakna[i].Start();

        }
    }

    public void Pozastav()
    {
        _rizeni.Pozastav();
    }

    public void Pokracuj()
    {
        _rizeni.Pokracuj();
    }

    public void Zastav()
    {
        _rizeni.Zastav();
        foreach (Thread vlakno in _vlakna)
        {
            vlakno.Join();
        }
    }

    public string Stav()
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
}