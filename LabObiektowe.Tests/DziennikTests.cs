using System;
using LabObiektowe;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace LabObiektowe.Tests;

[TestClass]
public class DziennikTests
{
    [TestMethod]
    public void DodajOcene_DlaCzworki_ZwiekszaLiczbeOcen()
    {
        // Arrange - przygotuj obiekt.
        Dziennik dziennik = new Dziennik();

        // Act - wykonaj operacje.
        dziennik.DodajOcene(4);

        // Assert - sprawdz wynik.
        Assert.AreEqual(1, dziennik.LiczbaOcen);
    }

    [TestMethod]
    public void Srednia_DlaTrzyIPiec_ZwracaCztery()
    {
        Dziennik dziennik = new Dziennik();
        dziennik.DodajOcene(3);
        dziennik.DodajOcene(5);

        double wynik = dziennik.Srednia();

        Assert.AreEqual(4.0, wynik, 0.0001);
    }

    [TestMethod]
    public void PobierzPozytywne_DlaJedenDwaPiec_ZwracaDwaIPiec()
    {
        Dziennik dziennik = new Dziennik();
        dziennik.DodajOcene(1);
        dziennik.DodajOcene(2);
        dziennik.DodajOcene(5);

        var wynik = dziennik.PobierzOcenyPozytywne();

        Assert.AreEqual(2, wynik.Count);
        Assert.AreEqual(2, wynik[0]);
        Assert.AreEqual(5, wynik[1]);
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(7)]
    public void DodajOcene_DlaBlednejOceny_RzucaWyjatek(int ocena)
    {
        Dziennik dziennik = new Dziennik();

        Assert.ThrowsExactly<ArgumentOutOfRangeException>(
            () => dziennik.DodajOcene(ocena));

        Assert.AreEqual(0, dziennik.LiczbaOcen);
    }

    [TestMethod]
    public void Srednia_DlaPustegoDziennika_RzucaWyjatek()
    {
        Dziennik dziennik = new Dziennik();

        Assert.ThrowsExactly<InvalidOperationException>(
            () => dziennik.Srednia());
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(6)]
    public void DodajOcene_DlaGranicy_ZapisujeOcene(int ocena)
    {
        Dziennik dziennik = new Dziennik();

        dziennik.DodajOcene(ocena);

        Assert.AreEqual(1, dziennik.LiczbaOcen);
        Assert.AreEqual((double)ocena, dziennik.Srednia(), 0.0001);
    }
}
