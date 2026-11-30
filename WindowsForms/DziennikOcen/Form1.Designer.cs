#nullable disable

namespace DziennikOcen
{
    partial class Form1
    {
        private Button btnDodajStudenta;
        private Button btnDodajOcene;
        private Button btnWyswietlOceny;
        private DataGridViewTextBoxColumn colImie;
        private DataGridViewTextBoxColumn colNazwisko;
        private DataGridViewTextBoxColumn colNrIndeksu;
        private DataGridViewTextBoxColumn colKierunek;
        private DataGridViewTextBoxColumn colLiczbaOcen;
        private DataGridView dgvStudenci;

        private void InitializeComponent()
        {
            btnDodajStudenta = new Button();
            btnDodajOcene = new Button();
            btnWyswietlOceny = new Button();
            colImie = new DataGridViewTextBoxColumn();
            colNazwisko = new DataGridViewTextBoxColumn();
            colNrIndeksu = new DataGridViewTextBoxColumn();
            colKierunek = new DataGridViewTextBoxColumn();
            colLiczbaOcen = new DataGridViewTextBoxColumn();
            dgvStudenci = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudenci).BeginInit();
            SuspendLayout();

            btnDodajStudenta.Name = "btnDodajStudenta";
            btnDodajStudenta.Location = new Point(18, 16);
            btnDodajStudenta.Size = new Size(130, 32);
            btnDodajStudenta.TabIndex = 0;
            btnDodajStudenta.Text = "Dodaj studenta";
            btnDodajStudenta.UseVisualStyleBackColor = true;
            btnDodajStudenta.Click += DodajStudenta_Click;

            btnDodajOcene.Name = "btnDodajOcene";
            btnDodajOcene.Location = new Point(158, 16);
            btnDodajOcene.Size = new Size(125, 32);
            btnDodajOcene.TabIndex = 1;
            btnDodajOcene.Text = "Dodaj ocenę";
            btnDodajOcene.UseVisualStyleBackColor = true;
            btnDodajOcene.Click += DodajOcene_Click;

            btnWyswietlOceny.Name = "btnWyswietlOceny";
            btnWyswietlOceny.Location = new Point(293, 16);
            btnWyswietlOceny.Size = new Size(130, 32);
            btnWyswietlOceny.TabIndex = 2;
            btnWyswietlOceny.Text = "Wyświetl oceny";
            btnWyswietlOceny.UseVisualStyleBackColor = true;
            btnWyswietlOceny.Click += WyswietlOceny_Click;

            colImie.Name = "colImie";
            colImie.HeaderText = "Imię";
            colImie.FillWeight = 90F;

            colNazwisko.Name = "colNazwisko";
            colNazwisko.HeaderText = "Nazwisko";
            colNazwisko.FillWeight = 104F;

            colNrIndeksu.Name = "colNrIndeksu";
            colNrIndeksu.HeaderText = "Nr indeksu";
            colNrIndeksu.FillWeight = 81F;

            colKierunek.Name = "colKierunek";
            colKierunek.HeaderText = "Kierunek";
            colKierunek.FillWeight = 114F;

            colLiczbaOcen.Name = "colLiczbaOcen";
            colLiczbaOcen.HeaderText = "Liczba ocen";
            colLiczbaOcen.FillWeight = 73F;

            dgvStudenci.Name = "dgvStudenci";
            dgvStudenci.Location = new Point(18, 63);
            dgvStudenci.Size = new Size(728, 350);
            dgvStudenci.TabIndex = 8;
            dgvStudenci.Columns.AddRange(colImie, colNazwisko, colNrIndeksu, colKierunek, colLiczbaOcen);
            dgvStudenci.AllowUserToAddRows = false;
            dgvStudenci.AllowUserToDeleteRows = false;
            dgvStudenci.AllowUserToResizeRows = false;
            dgvStudenci.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvStudenci.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudenci.ReadOnly = true;
            dgvStudenci.RowHeadersVisible = false;
            dgvStudenci.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudenci.MultiSelect = false;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(764, 432);
            Name = "Form1";
            Text = "Dziennik ocen";
            MinimumSize = new Size(606, 280);
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(btnDodajStudenta);
            Controls.Add(btnDodajOcene);
            Controls.Add(btnWyswietlOceny);
            Controls.Add(dgvStudenci);
            ((System.ComponentModel.ISupportInitialize)dgvStudenci).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
