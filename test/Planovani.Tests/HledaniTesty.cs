// Testy (Ondřej Kučera, C4c)
using Planovani.Core;

namespace Planovani.Tests;

public class HledaniTesty
{
    private static Zaznam _zaznam = new Zaznam();

    private static Oddeleni Nacti(string soubor)
    {
        return NacitaniOddeleni.Nacti(Path.Combine(AppContext.BaseDirectory, "config", soubor));
    }

    private static long Spocitej(Oddeleni oddeleni, long limit, int vlakna)
    {
        ParalelniHledani hledani = new ParalelniHledani(oddeleni, limit, 0, _zaznam);
        hledani.Spust(vlakna);
        hledani.Pockej();
        return hledani.PocetRozpisu;
    }

    [Fact]
    public void DvaLekariSeStridaji()
    {
        Assert.Equal(4, Spocitej(Nacti("vo1.json"), 0, 2));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(8)]
    public void PocetVlakenNemeniVysledek(int vlakna)
    {
        Assert.Equal(4066278, Spocitej(Nacti("vt2.json"), 0, vlakna));
    }

    [Fact]
    public void PravidlaPlatiDohromady()
    {
        Oddeleni oddeleni = Nacti("vu3.json");
        oddeleni.PocetDni = 2;
        Assert.Equal(8550, Spocitej(oddeleni, 0, 4));
    }

    [Fact]
    public void VlaknaNepreskociLimit()
    {
        Assert.Equal(10, Spocitej(Nacti("vu3.json"), 10, 8));
    }

    [Fact]
    public void NeznamyLekarVPravidleJeChyba()
    {
        Oddeleni oddeleni = Nacti("vu3.json");
        oddeleni.Pravidla[0].Lekari.Add("Karel");
        Assert.Throws<Exception>(() => OvereniOddeleni.Over(oddeleni));
    }

    [Fact]
    public void VypadekPoznaNepostradatelne()
    {
        string dvaLekari = Zastupitelnost.Proved(Nacti("vo1.json"), _zaznam);
        string petLekaru = Zastupitelnost.Proved(Nacti("vt2.json"), _zaznam);
        Assert.Contains("NEJDE ZASTOUPIT", dvaLekari);
        Assert.DoesNotContain("NEJDE ZASTOUPIT", petLekaru);
    }
}