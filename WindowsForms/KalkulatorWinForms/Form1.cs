using System.Globalization;

namespace KalkulatorWinForms;

public partial class Form1 : Form
{
    public Form1()
    {
        InitializeComponent();
    }

    private static readonly CultureInfo Pl = CultureInfo.GetCultureInfo("pl-PL");
    private decimal? pierwszaLiczba;
    private string? dzialanie;

    private bool Odczytaj(out decimal liczba)
    {
        if (decimal.TryParse(txtWyswietlacz.Text, NumberStyles.Number, Pl, out liczba))
            return true;

        MessageBox.Show("Liczby nie można odczytać. Użyj C i wpisz ją ponownie.");
        return false;
    }

    private void WybierzDzialanie(object? sender, EventArgs e)
    {
        if (sender is not Button przycisk)
            return;

        if (pierwszaLiczba.HasValue && !zacznijOdNowa)
        {
            MessageBox.Show("Zakończ bieżące działanie przyciskiem =.");
            return;
        }

        if (!Odczytaj(out decimal liczba))
            return;

        pierwszaLiczba = liczba;
        dzialanie = przycisk.Text;
        zacznijOdNowa = true;
    }

    private bool zacznijOdNowa = true;

    private void WpiszZnak(object? sender, EventArgs e)
    {
        if (sender is not Button przycisk)
            return;

        string tekst = zacznijOdNowa ? "0" : txtWyswietlacz.Text;
        string znak = przycisk.Text;

        if (znak == ",")
        {
            if (!tekst.Contains(','))
                tekst += ",";
        }
        else
        {
            tekst = tekst == "0" ? znak : tekst + znak;
        }

        txtWyswietlacz.Text = tekst;
        zacznijOdNowa = false;
    }

    private void Oblicz(object? sender, EventArgs e)
    {
        if (pierwszaLiczba is not decimal a || dzialanie is null ||
            zacznijOdNowa || !Odczytaj(out decimal b))
            return;

        if (dzialanie == "/" && b == 0)
        {
            MessageBox.Show("Nie można dzielić przez zero.");
            return;
        }

        try
        {
            decimal wynik = dzialanie switch
            {
                "+" => a + b,
                "-" => a - b,
                "*" => a * b,
                "/" => a / b,
                _ => throw new InvalidOperationException("Nieznane działanie.")
            };
            txtWyswietlacz.Text = wynik.ToString(Pl);
            ResetujDzialanie();
        }
        catch (OverflowException)
        {
            MessageBox.Show("Wynik jest za duży. Naciśnij C.");
        }
    }

    private void Wyczysc(object? sender, EventArgs e)
    {
        txtWyswietlacz.Text = "0";
        ResetujDzialanie();
    }

    private void ResetujDzialanie()
    {
        pierwszaLiczba = null;
        dzialanie = null;
        zacznijOdNowa = true;
    }

    private void UsunZnak(object? sender, EventArgs e)
    {
        if (zacznijOdNowa)
            return;

        string tekst = txtWyswietlacz.Text;
        txtWyswietlacz.Text = tekst.Length > 1 ? tekst[..^1] : "0";
    }
}
