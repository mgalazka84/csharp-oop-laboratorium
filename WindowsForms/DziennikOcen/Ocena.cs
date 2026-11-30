namespace DziennikOcen;

public sealed class Ocena
{
    public string Przedmiot { get; init; } = "";
    public DateTime Data { get; init; }
    public decimal Wartosc { get; init; }
}
