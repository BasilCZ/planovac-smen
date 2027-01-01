// Pauza, zastavení a limity (Ondřej Kučera, C4c)
namespace Planovani.Core;

public class Rizeni
{
    private ManualResetEventSlim _brana = new ManualResetEventSlim(true);
    private volatile bool _zastaveno = false;
    private long _limit;
    private int _sekundy;
    private long _nalezeno;
    private Timer? _casovac;

    public Rizeni(long limit, int sekundy)
    {
        _limit = limit;
        _sekundy = sekundy;
    }

    public void Pozastav()
    {
        _brana.Reset();
    }

    public void Pokracuj()
    {
        _brana.Set();
    }

    public void Zastav()
    {
        _zastaveno = true;
        _brana.Set();
    }

    public bool SmiPokracovat()
    {
        _brana.Wait();
        return !_zastaveno;
    }

    public bool Pozastaveno
    {
        get => !_brana.IsSet;
    }

    public void SpustOdpocet()
    {
        if (_sekundy > 0)
        {
            _casovac = new Timer(nic => Zastav(), null, _sekundy * 1000, Timeout.Infinite);
        }
    }

    public bool ZapocitejRozpis()
    {
        if (_limit == 0)
        {
            return true;
        }
        
        long poradi = Interlocked.Increment(ref _nalezeno);
        if (poradi >= _limit)
        {
            Zastav();
        }

        if (poradi <= _limit)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool Zastaveno
    {
        get => _zastaveno;
        set => _zastaveno = value;
    }
}