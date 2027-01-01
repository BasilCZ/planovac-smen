// Uložení a výpis rozpisů (Ondřej Kučera, C4c)
namespace Planovani.Core;

public class Vysledky
{
    private const int Maximum = 1000;
    private object _zamek = new object();
    private List<ulong[]> _rozpisy = new();
    private volatile bool _plno = false;
    private Oddeleni _oddeleni;
    private List<Sluzba> _sluzby;
    private static string[] _dny = ["ne", "po", "út", "st", "čt", "pá", "so"];

    public Vysledky(Oddeleni oddeleni, List<Sluzba> sluzby)
    {
        _oddeleni = oddeleni;
        _sluzby = sluzby;
    }

    public void Pridej(ulong[] rozpis)
    {
        if (_plno)
        {
            return;
        }

        lock (_zamek)
        {
            if (_rozpisy.Count < Maximum)
            {
                _rozpisy.Add((ulong[])rozpis.Clone());
            }
            else
            {
                _plno = true;
            }
        }
    }

    private string PrevedNaText(int cislo)
    {
        ulong[] rozpis = _rozpisy[cislo - 1];
        string text = $"Rozpis {cislo}\n";
        for (int i = 0; i < _sluzby.Count; i++)
        {
            DateOnly datum = _oddeleni.Zacatek.AddDays(_sluzby[i].Den);
            text += $" {datum:dd.MM.}";
            if (_sluzby[i].Nocni)
            {
                text += " noc:";
            }
            else
            {
                text += " den:";
            }

            ulong cisloLekare = 1;
            foreach (Lekar lekar in _oddeleni.Lekari)
            {
                if ((rozpis[i] & cisloLekare) != 0)
                {
                    text += " " + lekar.Jmeno;
                }

                cisloLekare *= 2;
            }

            text += "\n";
        }

        return text;
    }

    public string Vypis(int cislo)
    {
        lock (_zamek)
        {
            if (cislo < 1 || cislo > _rozpisy.Count)
            {
                return $"Takový rozpis není, uložených je {_rozpisy.Count}\n";
            }

            return PrevedNaText(cislo) + "\n" + SluzbyLekaru(cislo);
        }
    }

    public int Uloz(string cesta)
    {
        lock (_zamek)
        {
            string text = "";
            for (int i = 1; i <= _rozpisy.Count; i++)
            {
                text += PrevedNaText(i) + "\n";
            }
            File.WriteAllText(cesta,text);
            return _rozpisy.Count;
        }
    }

    private string SluzbyLekaru(int cislo)
    {
        ulong[] rozpis = _rozpisy[cislo - 1];
        string text = "";
        ulong cisloLekare = 1;
        foreach (Lekar lekar in _oddeleni.Lekari)
        {
            string denni = "";
            string nocni = "";
            for (int i = 0; i < _sluzby.Count; i++)
            {
                if ((rozpis[i] & cisloLekare) != 0)
                {
                    DateOnly datum = _oddeleni.Zacatek.AddDays(_sluzby[i].Den);
                    string den = $", {_dny[(int)datum.DayOfWeek]} {datum:dd.MM.}";
                    if (_sluzby[i].Nocni)
                    {
                        nocni += den;
                    }
                    else
                    {
                        denni += den;
                    }
                }
            }

            string jmeno = lekar.Jmeno;
            if (denni == "" && nocni == "")
            {
                text += $"{jmeno.PadRight(12)} bez služby\n";
            }

            if (denni != "")
            {
                text += $"{jmeno.PadRight(12)} den {denni.Substring(2)}\n";
                jmeno = "";
            }

            if (nocni != "")
            {
                text += $"{jmeno.PadRight(12)} noc {nocni.Substring(2)}\n";
            }

            cisloLekare *= 2;
        }

        return text;
    }
}