namespace Planovani.Core;

public class Sluzba
{
    private int _den;
    private bool _nocni;
    private int _pocetLekaru;
    private ulong _dostupni;

    public int Den
    {
        get => _den;
        set => _den = value;
    }

    public bool Nocni
    {
        get => _nocni;
        set => _nocni = value;
    }

    public int PocetLekaru
    {
        get => _pocetLekaru;
        set => _pocetLekaru = value;
    }

    public ulong Dostupni
    {
        get => _dostupni;
        set => _dostupni = value;
    }

    public Sluzba(int den, bool nocni)
    {
        _den = den;
        _nocni = nocni;
    }
}