// Druhy pravidel (Ondřej Kučera, C4c)
using System.Text.Json.Serialization;

namespace Planovani.Core;


[JsonConverter(typeof(JsonStringEnumConverter<TypPravidla>))]
public enum TypPravidla
{
    Nezadano,
    Obsazeni,
    Nemuze,
    Minimum,
    Maximum,
    PoNocniVolno,
    Kvalifikace,
    NesmiSpolu,
    JenS,
    NeDveNoci,
    MaximumVKuse
}