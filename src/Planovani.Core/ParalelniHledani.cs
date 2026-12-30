namespace Planovani.Core;

public class ParalelniHledani
{
    private Oddeleni _oddeleni;
    private List<Sluzba> _sluzby;
    private List<ulong[]> _ulohy;
    private int _hloubka;
    private int _posledniUloha = -1;
    private long _pocetRozpisu;

    public long PocetRozpisu
    {
        get => Interlocked.Read(ref _pocetRozpisu);
    }

    public ParalelniHledani(Oddeleni oddeleni)
    {
        _oddeleni = oddeleni;
        _sluzby = PripravaSluzeb.Vytvor(oddeleni);
        _hloubka = Math.Min(4, _sluzby.Count);
        HledaniRozpisu hledani = new HledaniRozpisu(_oddeleni, _sluzby);
        _ulohy = hledani.VytvorUlohy(_hloubka);
    }

    private void Pracuj()
    {
        HledaniRozpisu hledani = new HledaniRozpisu(_oddeleni, _sluzby);
        int cislo = Interlocked.Increment(ref _posledniUloha);
        while (cislo < _ulohy.Count)
        {
            hledani.VyresUlohu(_ulohy[cislo], _hloubka);
            cislo = Interlocked.Increment(ref _posledniUloha);
        }
        Interlocked.Add(ref _pocetRozpisu, hledani.PocetRozpisu);
    }
    
    public void Spust(int pocetVlaken)
    {
        Thread[] vlakna = new Thread[pocetVlaken];
        for (int i = 0; i < pocetVlaken; i++)
        {
            vlakna[i] = new Thread(Pracuj);
            vlakna[i].Start();
        }

        foreach (Thread vlakno in vlakna)
        {
            vlakno.Join();
        }
    }
}