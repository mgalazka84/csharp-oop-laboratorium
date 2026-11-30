#nullable disable

namespace DziennikOcen
{
    partial class WyswietlOceny
    {
        private Label lblStudent;
        private DataGridViewTextBoxColumn colPrzedmiot;
        private DataGridViewTextBoxColumn colData;
        private DataGridViewTextBoxColumn colWartosc;
        private DataGridView dgvOceny;
        private Label lblSrednia;
        private Button btnAnuluj;

        private void InitializeComponent()
        {
            lblStudent = new Label();
            colPrzedmiot = new DataGridViewTextBoxColumn();
            colData = new DataGridViewTextBoxColumn();
            colWartosc = new DataGridViewTextBoxColumn();
            dgvOceny = new DataGridView();
            lblSrednia = new Label();
            btnAnuluj = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvOceny).BeginInit();
            SuspendLayout();

            lblStudent.Name = "lblStudent";
            lblStudent.Location = new Point(18, 18);
            lblStudent.Size = new Size(524, 31);
            lblStudent.TabIndex = 0;
            lblStudent.Text = "";

            colPrzedmiot.Name = "colPrzedmiot";
            colPrzedmiot.HeaderText = "Przedmiot";
            colPrzedmiot.FillWeight = 130F;

            colData.Name = "colData";
            colData.HeaderText = "Data";
            colData.FillWeight = 70F;

            colWartosc.Name = "colWartosc";
            colWartosc.HeaderText = "Ocena";
            colWartosc.FillWeight = 49F;

            dgvOceny.Name = "dgvOceny";
            dgvOceny.Location = new Point(18, 59);
            dgvOceny.Size = new Size(524, 235);
            dgvOceny.TabIndex = 4;
            dgvOceny.Columns.AddRange(colPrzedmiot, colData, colWartosc);
            dgvOceny.AllowUserToAddRows = false;
            dgvOceny.AllowUserToDeleteRows = false;
            dgvOceny.AllowUserToResizeRows = false;
            dgvOceny.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvOceny.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOceny.ReadOnly = true;
            dgvOceny.RowHeadersVisible = false;

            lblSrednia.Name = "lblSrednia";
            lblSrednia.Location = new Point(18, 310);
            lblSrednia.Size = new Size(390, 28);
            lblSrednia.TabIndex = 5;
            lblSrednia.Text = "";
            lblSrednia.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnAnuluj.Name = "btnAnuluj";
            btnAnuluj.Location = new Point(441, 310);
            btnAnuluj.Size = new Size(101, 32);
            btnAnuluj.TabIndex = 6;
            btnAnuluj.Text = "Zamknij";
            btnAnuluj.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnAnuluj.DialogResult = DialogResult.Cancel;
            btnAnuluj.UseVisualStyleBackColor = true;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(560, 362);
            Name = "WyswietlOceny";
            Text = "Oceny studenta";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            CancelButton = btnAnuluj;
            AcceptButton = btnAnuluj;
            Controls.Add(lblStudent);
            Controls.Add(dgvOceny);
            Controls.Add(lblSrednia);
            Controls.Add(btnAnuluj);
            ((System.ComponentModel.ISupportInitialize)dgvOceny).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
