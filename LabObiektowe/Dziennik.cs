using System;
using System.Collections.Generic;
using System.Linq;

namespace LabObiektowe;

public class Dziennik
{
    private readonly List<int> oceny = new List<int>();

    public int LiczbaOcen
    {
        get { return oceny.Count; }
    }

    public void DodajOcene(int ocena)
    {
        if (ocena < 1 || ocena > 6)
        {
            throw new ArgumentOutOfRangeException(
                nameof(ocena), "Ocena musi byc od 1 do 6.");
        }

        oceny.Add(ocena);
    }

    public double Srednia()
    {
        if (oceny.Count == 0)
        {
            throw new InvalidOperationException(
                "Brak ocen w dzienniku.");
        }

        return oceny.Average();
    }

    public List<int> PobierzOcenyPozytywne()
    {
        return oceny.Where(ocena => ocena >= 2).ToList();
    }
}
