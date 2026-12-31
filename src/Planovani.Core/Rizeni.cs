namespace Planovani.Core;

public class Rizeni
{
    private ManualResetEventSlim _brana = new ManualResetEventSlim(true);
    private volatile bool _zastaveno = false;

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
}