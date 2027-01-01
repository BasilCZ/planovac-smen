// Lékař a jeho kvalifikace (Ondřej Kučera, C4c)
namespace Planovani.Core;

public class Lekar
{
    private string _jmeno = "";
    private List<string> _kvalifikace = new();

    public string Jmeno
    {
        get => _jmeno;
        set => _jmeno = value ?? throw new ArgumentNullException(nameof(value));
    }

    public List<string> Kvalifikace
    {
        get => _kvalifikace;
        set => _kvalifikace = value ?? throw new ArgumentNullException(nameof(value));
    }
}