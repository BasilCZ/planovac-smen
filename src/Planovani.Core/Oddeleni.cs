// Zadání jednoho oddělení (Ondřej Kučera, C4c)
namespace Planovani.Core;

public class Oddeleni
{
    private DateOnly _zacatek;
    private int _pocetDni;
    private List<Lekar> _lekari = new();
    private List<Pravidlo> _pravidla = new();

    public DateOnly Zacatek
    {
        get => _zacatek;
        set => _zacatek = value;
    }

    public int PocetDni
    {
        get => _pocetDni;
        set => _pocetDni = value;
    }

    public List<Lekar> Lekari
    {
        get => _lekari;
        set => _lekari = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<Pravidlo> Pravidla
    {
        get => _pravidla;
        set => _pravidla = value ?? throw new ArgumentNullException(nameof(value));
    }
}