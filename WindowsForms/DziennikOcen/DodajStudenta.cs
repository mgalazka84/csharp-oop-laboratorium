namespace DziennikOcen;

public partial class DodajStudenta : Form
{
    public DodajStudenta()
    {
        InitializeComponent();
    }

    public Student? Wynik { get; private set; }

    private void Zapisz(object? sender, EventArgs e)
    {
        string imie = txtImie.Text.Trim();
        string nazwisko = txtNazwisko.Text.Trim();
        string indeks = txtNrIndeksu.Text.Trim();
        string kierunek = txtKierunek.Text.Trim();

        if (imie.Length == 0 || nazwisko.Length == 0 ||
            indeks.Length == 0 || kierunek.Length == 0)
        {
            MessageBox.Show("Uzupełnij wszystkie pola.");
            return;
        }

        Wynik = new Student
        {
            Imie = imie,
            Nazwisko = nazwisko,
            NrIndeksu = indeks,
            Kierunek = kierunek
        };
        DialogResult = DialogResult.OK;
    }
}
