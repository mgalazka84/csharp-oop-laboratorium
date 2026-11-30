#nullable disable

namespace DziennikOcen
{
    partial class DodajOcene
    {
        private Label lblStudent;
        private Label lblPrzedmiot;
        private TextBox txtPrzedmiot;
        private Label lblData;
        private DateTimePicker dtpData;
        private Label lblOcena;
        private NumericUpDown nudOcena;
        private Button btnZapisz;
        private Button btnAnuluj;

        private void InitializeComponent()
        {
            lblStudent = new Label();
            lblPrzedmiot = new Label();
            txtPrzedmiot = new TextBox();
            lblData = new Label();
            dtpData = new DateTimePicker();
            lblOcena = new Label();
            nudOcena = new NumericUpDown();
            btnZapisz = new Button();
            btnAnuluj = new Button();
            SuspendLayout();

            lblStudent.Name = "lblStudent";
            lblStudent.Location = new Point(18, 16);
            lblStudent.Size = new Size(368, 25);
            lblStudent.TabIndex = 0;
            lblStudent.Text = "Ocena dla studenta";

            lblPrzedmiot.Name = "lblPrzedmiot";
            lblPrzedmiot.Location = new Point(18, 55);
            lblPrzedmiot.Size = new Size(96, 23);
            lblPrzedmiot.TabIndex = 1;
            lblPrzedmiot.Text = "Przedmiot";

            txtPrzedmiot.Name = "txtPrzedmiot";
            txtPrzedmiot.Location = new Point(118, 52);
            txtPrzedmiot.Size = new Size(268, 23);
            txtPrzedmiot.TabIndex = 2;

            lblData.Name = "lblData";
            lblData.Location = new Point(18, 91);
            lblData.Size = new Size(96, 23);
            lblData.TabIndex = 3;
            lblData.Text = "Data";

            dtpData.Name = "dtpData";
            dtpData.Location = new Point(118, 89);
            dtpData.Size = new Size(140, 23);
            dtpData.TabIndex = 4;
            dtpData.Format = DateTimePickerFormat.Short;

            lblOcena.Name = "lblOcena";
            lblOcena.Location = new Point(18, 128);
            lblOcena.Size = new Size(96, 23);
            lblOcena.TabIndex = 5;
            lblOcena.Text = "Ocena";

            nudOcena.Name = "nudOcena";
            nudOcena.Location = new Point(118, 126);
            nudOcena.Size = new Size(85, 23);
            nudOcena.TabIndex = 6;
            nudOcena.DecimalPlaces = 1;
            nudOcena.Minimum = 2M;
            nudOcena.Maximum = 5M;
            nudOcena.Increment = 0.5M;
            nudOcena.Value = 3M;

            btnZapisz.Name = "btnZapisz";
            btnZapisz.Location = new Point(194, 178);
            btnZapisz.Size = new Size(91, 32);
            btnZapisz.TabIndex = 7;
            btnZapisz.Text = "Dodaj";
            btnZapisz.UseVisualStyleBackColor = true;
            btnZapisz.Click += Zapisz;

            btnAnuluj.Name = "btnAnuluj";
            btnAnuluj.Location = new Point(295, 178);
            btnAnuluj.Size = new Size(91, 32);
            btnAnuluj.TabIndex = 8;
            btnAnuluj.Text = "Anuluj";
            btnAnuluj.DialogResult = DialogResult.Cancel;
            btnAnuluj.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 230);
            Name = "DodajOcene";
            Text = "Dodaj ocenę";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            CancelButton = btnAnuluj;
            AcceptButton = btnZapisz;
            Controls.Add(lblStudent);
            Controls.Add(lblPrzedmiot);
            Controls.Add(txtPrzedmiot);
            Controls.Add(lblData);
            Controls.Add(dtpData);
            Controls.Add(lblOcena);
            Controls.Add(nudOcena);
            Controls.Add(btnZapisz);
            Controls.Add(btnAnuluj);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
