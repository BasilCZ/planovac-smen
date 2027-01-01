// Jedna denní nebo noční služba (Ondřej Kučera, C4c)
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
    }

    public ulong Dostupni
    {
        get => _dostupni;
        set => _dostupni = value;
    }

    public Sluzba(int den, bool nocni, int pocetLekaru, ulong dostupni)
    {
        _den = den;
        _nocni = nocni;
        _pocetLekaru = pocetLekaru;
        _dostupni = dostupni;
    }
}