namespace DziennikOcen;

public partial class WyswietlOceny : Form
{
    public WyswietlOceny()
    {
        InitializeComponent();
    }

    public WyswietlOceny(Student student) : this()
    {
        lblStudent.Text = $"{student.Imie} {student.Nazwisko} " +
                          $"({student.NrIndeksu}) - {student.Kierunek}";

        foreach (Ocena ocena in student.Oceny)
        {
            dgvOceny.Rows.Add(
                ocena.Przedmiot, ocena.Data.ToString("dd.MM.yyyy"), ocena.Wartosc);
        }

        lblSrednia.Text = student.Oceny.Count == 0
            ? "Brak ocen"
            : $"Średnia ocen: {student.Oceny.Average(ocena => ocena.Wartosc):0.00}";
    }
}
