using System;
using System.Collections.Generic;
using LabObiektowe;

Dziennik dziennik = new Dziennik();
dziennik.DodajOcene(1);
dziennik.DodajOcene(3);
dziennik.DodajOcene(5);

Console.WriteLine($"Liczba ocen: {dziennik.LiczbaOcen}");
Console.WriteLine($"Srednia: {dziennik.Srednia():0.00}");

List<int> pozytywne = dziennik.PobierzOcenyPozytywne();
Console.WriteLine("Pozytywne: " + string.Join(", ", pozytywne));

try
{
    dziennik.DodajOcene(7);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Blad: ocena musi byc od 1 do 6.");
}
finally
{
    Console.WriteLine("Proba zakonczona.");
}

Console.WriteLine($"Liczba po bledzie: {dziennik.LiczbaOcen}");
