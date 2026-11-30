#nullable disable

namespace DziennikOcen
{
    partial class DodajStudenta
    {
        private Label lblImie;
        private TextBox txtImie;
        private Label lblNazwisko;
        private TextBox txtNazwisko;
        private Label lblNrIndeksu;
        private TextBox txtNrIndeksu;
        private Label lblKierunek;
        private TextBox txtKierunek;
        private Button btnZapisz;
        private Button btnAnuluj;

        private void InitializeComponent()
        {
            lblImie = new Label();
            txtImie = new TextBox();
            lblNazwisko = new Label();
            txtNazwisko = new TextBox();
            lblNrIndeksu = new Label();
            txtNrIndeksu = new TextBox();
            lblKierunek = new Label();
            txtKierunek = new TextBox();
            btnZapisz = new Button();
            btnAnuluj = new Button();
            SuspendLayout();

            lblImie.Name = "lblImie";
            lblImie.Location = new Point(18, 23);
            lblImie.Size = new Size(107, 24);
            lblImie.TabIndex = 0;
            lblImie.Text = "Imię";

            txtImie.Name = "txtImie";
            txtImie.Location = new Point(132, 20);
            txtImie.Size = new Size(220, 23);
            txtImie.TabIndex = 1;

            lblNazwisko.Name = "lblNazwisko";
            lblNazwisko.Location = new Point(18, 60);
            lblNazwisko.Size = new Size(107, 24);
            lblNazwisko.TabIndex = 2;
            lblNazwisko.Text = "Nazwisko";

            txtNazwisko.Name = "txtNazwisko";
            txtNazwisko.Location = new Point(132, 57);
            txtNazwisko.Size = new Size(220, 23);
            txtNazwisko.TabIndex = 3;

            lblNrIndeksu.Name = "lblNrIndeksu";
            lblNrIndeksu.Location = new Point(18, 97);
            lblNrIndeksu.Size = new Size(107, 24);
            lblNrIndeksu.TabIndex = 4;
            lblNrIndeksu.Text = "Numer indeksu";

            txtNrIndeksu.Name = "txtNrIndeksu";
            txtNrIndeksu.Location = new Point(132, 94);
            txtNrIndeksu.Size = new Size(220, 23);
            txtNrIndeksu.TabIndex = 5;

            lblKierunek.Name = "lblKierunek";
            lblKierunek.Location = new Point(18, 134);
            lblKierunek.Size = new Size(107, 24);
            lblKierunek.TabIndex = 6;
            lblKierunek.Text = "Kierunek";

            txtKierunek.Name = "txtKierunek";
            txtKierunek.Location = new Point(132, 131);
            txtKierunek.Size = new Size(220, 23);
            txtKierunek.TabIndex = 7;

            btnZapisz.Name = "btnZapisz";
            btnZapisz.Location = new Point(158, 176);
            btnZapisz.Size = new Size(90, 32);
            btnZapisz.TabIndex = 8;
            btnZapisz.Text = "Dodaj";
            btnZapisz.UseVisualStyleBackColor = true;
            btnZapisz.Click += Zapisz;

            btnAnuluj.Name = "btnAnuluj";
            btnAnuluj.Location = new Point(259, 176);
            btnAnuluj.Size = new Size(93, 32);
            btnAnuluj.TabIndex = 9;
            btnAnuluj.Text = "Anuluj";
            btnAnuluj.DialogResult = DialogResult.Cancel;
            btnAnuluj.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 228);
            Name = "DodajStudenta";
            Text = "Dodaj studenta";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            CancelButton = btnAnuluj;
            AcceptButton = btnZapisz;
            Controls.Add(lblImie);
            Controls.Add(txtImie);
            Controls.Add(lblNazwisko);
            Controls.Add(txtNazwisko);
            Controls.Add(lblNrIndeksu);
            Controls.Add(txtNrIndeksu);
            Controls.Add(lblKierunek);
            Controls.Add(txtKierunek);
            Controls.Add(btnZapisz);
            Controls.Add(btnAnuluj);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
