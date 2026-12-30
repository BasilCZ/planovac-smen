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
    }

    public bool Nocni
    {
        get => _nocni;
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

    public Sluzba(int den, bool nocni, ulong dostupni)
    {
        _den = den;
        _nocni = nocni;
        _dostupni = dostupni;
    }
}