namespace DziennikOcen;

public sealed class Student
{
    public string Imie { get; init; } = "";
    public string Nazwisko { get; init; } = "";
    public string NrIndeksu { get; init; } = "";
    public string Kierunek { get; init; } = "";
    public List<Ocena> Oceny { get; } = new();
}
