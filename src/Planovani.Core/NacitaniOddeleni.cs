using System.Text.Json;

namespace Planovani.Core;

public static class NacitaniOddeleni
{
    public static Oddeleni Nacti(string cesta)
    {
        string text = File.ReadAllText(cesta);
        return JsonSerializer.Deserialize<Oddeleni>(text, JsonSerializerOptions.Strict)
               ?? throw new InvalidDataException("V souboru není žádné oddělení.");
    }
}