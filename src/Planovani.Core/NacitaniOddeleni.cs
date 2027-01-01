// Načtení zadání ze souboru (Ondřej Kučera, C4c)
using System.Text.Json;

namespace Planovani.Core;

public static class NacitaniOddeleni
{
    public static Oddeleni Nacti(string cesta)
    {
        if (!File.Exists(cesta))
        {
            throw new Exception($"Soubor {cesta} tu není.");
        }
        string text = File.ReadAllText(cesta);
        Oddeleni oddeleni = JsonSerializer.Deserialize<Oddeleni>(text, JsonSerializerOptions.Strict) ?? throw new InvalidDataException("V souboru není žádné oddělení.");
        OvereniOddeleni.Over(oddeleni);
        return oddeleni;
    }
}