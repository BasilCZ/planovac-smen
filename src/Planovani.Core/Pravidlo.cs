// Jedno pravidlo ze zadání (Ondřej Kučera, C4c)
namespace Planovani.Core;

public class Pravidlo
{
    private TypPravidla _typ;
    private string _sluzba = "";
    private List<string> _lekari = new();
    private List<string> _dny = new();
    private int _pocet;
    private string _kvalifikace = "";
    private List<string> _kolegove = new();
    private int _zacinaDnem;
    private int _konciDnem;

    public TypPravidla Typ
    {
        get => _typ;
        set => _typ = value;
    }

    public string Sluzba
    {
        get => _sluzba;
        set => _sluzba = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<string> Lekari
    {
        get => _lekari;
        set => _lekari = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<string> Dny
    {
        get => _dny;
        set => _dny = value ?? throw new ArgumentNullException(nameof(value));
    }

    public int Pocet
    {
        get => _pocet;
        set => _pocet = value;
    }

    public string Kvalifikace
    {
        get => _kvalifikace;
        set => _kvalifikace = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<string> Kolegove
    {
        get => _kolegove;
        set => _kolegove = value ?? throw new ArgumentNullException(nameof(value));
    }

    public int ZacinaDnem
    {
        get => _zacinaDnem;
        set => _zacinaDnem = value;
    }

    public int KonciDnem
    {
        get => _konciDnem;
        set => _konciDnem = value;
    }
}