#nullable disable

namespace WinFormsStart
{
    partial class Form1
    {
        private Label lblImie;
        private TextBox txtImie;
        private Button btnPrzywitaj;
        private Label lblPowitanie;
        private Label lblLicznik;
        private Button btnDodaj;
        private Button btnReset;

        private void InitializeComponent()
        {
            lblImie = new Label();
            txtImie = new TextBox();
            btnPrzywitaj = new Button();
            lblPowitanie = new Label();
            lblLicznik = new Label();
            btnDodaj = new Button();
            btnReset = new Button();
            SuspendLayout();

            lblImie.Name = "lblImie";
            lblImie.Location = new Point(18, 24);
            lblImie.Size = new Size(49, 23);
            lblImie.TabIndex = 0;
            lblImie.Text = "Imię";

            txtImie.Name = "txtImie";
            txtImie.Location = new Point(71, 20);
            txtImie.Size = new Size(228, 23);
            txtImie.TabIndex = 1;

            btnPrzywitaj.Name = "btnPrzywitaj";
            btnPrzywitaj.Location = new Point(311, 17);
            btnPrzywitaj.Size = new Size(133, 29);
            btnPrzywitaj.TabIndex = 2;
            btnPrzywitaj.Text = "Przywitaj";
            btnPrzywitaj.UseVisualStyleBackColor = true;
            btnPrzywitaj.Click += btnPrzywitaj_Click;

            lblPowitanie.Name = "lblPowitanie";
            lblPowitanie.Location = new Point(18, 61);
            lblPowitanie.Size = new Size(426, 38);
            lblPowitanie.TabIndex = 3;
            lblPowitanie.Text = "Tutaj pojawi się powitanie.";

            lblLicznik.Name = "lblLicznik";
            lblLicznik.Location = new Point(18, 112);
            lblLicznik.Size = new Size(426, 24);
            lblLicznik.TabIndex = 4;
            lblLicznik.Text = "Liczba kliknięć: 0";

            btnDodaj.Name = "btnDodaj";
            btnDodaj.Location = new Point(18, 146);
            btnDodaj.Size = new Size(139, 32);
            btnDodaj.TabIndex = 5;
            btnDodaj.Text = "Dodaj kliknięcie";
            btnDodaj.UseVisualStyleBackColor = true;
            btnDodaj.Click += btnDodaj_Click;

            btnReset.Name = "btnReset";
            btnReset.Location = new Point(169, 146);
            btnReset.Size = new Size(98, 32);
            btnReset.TabIndex = 6;
            btnReset.Text = "Wyzeruj";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 225);
            Name = "Form1";
            Text = "Pierwsze okno";
            AcceptButton = btnPrzywitaj;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(lblImie);
            Controls.Add(txtImie);
            Controls.Add(btnPrzywitaj);
            Controls.Add(lblPowitanie);
            Controls.Add(lblLicznik);
            Controls.Add(btnDodaj);
            Controls.Add(btnReset);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
