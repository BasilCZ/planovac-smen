namespace Planovani.Core;

public class Pravidlo
{
    private string _typ = "";
    private string _sluzba = "";
    private List<string> _lekari = new();
    private List<string> _dny = new();
    private int _pocet;
    private string _kvalifikace = "";
    private List<string> _kolegove = new();

    public string Typ
    {
        get => _typ;
        set => _typ = value ?? throw new ArgumentNullException(nameof(value));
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
}