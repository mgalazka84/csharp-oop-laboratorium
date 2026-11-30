namespace DziennikOcen;

public partial class DodajOcene : Form
{
    public DodajOcene()
    {
        InitializeComponent();
    }

    public DodajOcene(Student student) : this()
    {
        lblStudent.Text = $"Ocena dla {student.Imie} {student.Nazwisko}";
    }

    public Ocena? Wynik { get; private set; }

    private void Zapisz(object? sender, EventArgs e)
    {
        string przedmiot = txtPrzedmiot.Text.Trim();
        if (przedmiot.Length == 0)
        {
            MessageBox.Show("Wpisz nazwę przedmiotu.");
            return;
        }

        Wynik = new Ocena
        {
            Przedmiot = przedmiot,
            Data = dtpData.Value.Date,
            Wartosc = nudOcena.Value
        };
        DialogResult = DialogResult.OK;
    }
}
