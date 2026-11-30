namespace WinFormsStart;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private int licznik = 0;

    private void btnDodaj_Click(object? sender, EventArgs e)
    {
        licznik++;
        lblLicznik.Text = $"Liczba kliknięć: {licznik}";
    }

    private void btnReset_Click(object? sender, EventArgs e)
    {
        licznik = 0;
        lblLicznik.Text = "Liczba kliknięć: 0";
    }

    private void btnPrzywitaj_Click(object? sender, EventArgs e)
    {
        string imie = txtImie.Text.Trim();
        if (imie.Length == 0)
        {
            lblPowitanie.Text = "Wpisz imię.";
            return;
        }

        lblPowitanie.Text = $"Cześć, {imie}!";
    }
}
