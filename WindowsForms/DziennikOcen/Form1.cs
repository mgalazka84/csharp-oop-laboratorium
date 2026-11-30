namespace DziennikOcen;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private readonly List<Student> studenci = new();

    private void DodajStudenta_Click(object? sender, EventArgs e)
    {
        using var okno = new DodajStudenta();
        if (okno.ShowDialog(this) != DialogResult.OK || okno.Wynik is not Student s)
            return;

        if (studenci.Any(inny => inny.NrIndeksu == s.NrIndeksu))
        {
            MessageBox.Show("Istnieje już student z tym numerem indeksu.");
            return;
        }

        int indeksWiersza = dgvStudenci.Rows.Add(
            s.Imie, s.Nazwisko, s.NrIndeksu, s.Kierunek, s.Oceny.Count);
        dgvStudenci.Rows[indeksWiersza].Tag = s;
        studenci.Add(s);
    }

    private DataGridViewRow? PobierzZaznaczonyWiersz()
    {
        if (dgvStudenci.SelectedRows.Count == 0)
            return null;

        return dgvStudenci.SelectedRows[0];
    }

    private void DodajOcene_Click(object? sender, EventArgs e)
    {
        DataGridViewRow? wiersz = PobierzZaznaczonyWiersz();
        if (wiersz is null || wiersz.Tag is not Student student)
        {
            MessageBox.Show("Najpierw wybierz studenta.");
            return;
        }

        using var okno = new DodajOcene(student);
        if (okno.ShowDialog(this) == DialogResult.OK && okno.Wynik is Ocena ocena)
        {
            student.Oceny.Add(ocena);
            wiersz.Cells["colLiczbaOcen"].Value = student.Oceny.Count;
        }
    }

    private void WyswietlOceny_Click(object? sender, EventArgs e)
    {
        if (PobierzZaznaczonyWiersz()?.Tag is not Student student)
        {
            MessageBox.Show("Najpierw wybierz studenta.");
            return;
        }

        using var okno = new WyswietlOceny(student);
        okno.ShowDialog(this);
    }
}
