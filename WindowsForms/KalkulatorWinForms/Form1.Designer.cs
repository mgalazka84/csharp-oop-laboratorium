#nullable disable

namespace KalkulatorWinForms
{
    partial class Form1
    {
        private TextBox txtWyswietlacz;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnDziel;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnMnoz;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnMinus;
        private Button btn0;
        private Button btnPrzecinek;
        private Button btnRowna;
        private Button btnPlus;
        private Button btnC;
        private Button btnUsunZnak;

        private void InitializeComponent()
        {
            txtWyswietlacz = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnDziel = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnMnoz = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnMinus = new Button();
            btn0 = new Button();
            btnPrzecinek = new Button();
            btnRowna = new Button();
            btnPlus = new Button();
            btnC = new Button();
            btnUsunZnak = new Button();
            SuspendLayout();

            txtWyswietlacz.Name = "txtWyswietlacz";
            txtWyswietlacz.Location = new Point(12, 12);
            txtWyswietlacz.Size = new Size(296, 43);
            txtWyswietlacz.TabIndex = 0;
            txtWyswietlacz.Text = "0";
            txtWyswietlacz.Font = new Font("Segoe UI", 21F);
            txtWyswietlacz.ReadOnly = true;
            txtWyswietlacz.TextAlign = HorizontalAlignment.Right;

            btn7.Name = "btn7";
            btn7.Location = new Point(12, 66);
            btn7.Size = new Size(68, 44);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.Font = new Font("Segoe UI", 14F);
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += WpiszZnak;

            btn8.Name = "btn8";
            btn8.Location = new Point(88, 66);
            btn8.Size = new Size(68, 44);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.Font = new Font("Segoe UI", 14F);
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += WpiszZnak;

            btn9.Name = "btn9";
            btn9.Location = new Point(164, 66);
            btn9.Size = new Size(68, 44);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.Font = new Font("Segoe UI", 14F);
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += WpiszZnak;

            btnDziel.Name = "btnDziel";
            btnDziel.Location = new Point(240, 66);
            btnDziel.Size = new Size(68, 44);
            btnDziel.TabIndex = 4;
            btnDziel.Text = "/";
            btnDziel.Font = new Font("Segoe UI", 14F);
            btnDziel.UseVisualStyleBackColor = true;
            btnDziel.Click += WybierzDzialanie;

            btn4.Name = "btn4";
            btn4.Location = new Point(12, 118);
            btn4.Size = new Size(68, 44);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.Font = new Font("Segoe UI", 14F);
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += WpiszZnak;

            btn5.Name = "btn5";
            btn5.Location = new Point(88, 118);
            btn5.Size = new Size(68, 44);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.Font = new Font("Segoe UI", 14F);
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += WpiszZnak;

            btn6.Name = "btn6";
            btn6.Location = new Point(164, 118);
            btn6.Size = new Size(68, 44);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.Font = new Font("Segoe UI", 14F);
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += WpiszZnak;

            btnMnoz.Name = "btnMnoz";
            btnMnoz.Location = new Point(240, 118);
            btnMnoz.Size = new Size(68, 44);
            btnMnoz.TabIndex = 8;
            btnMnoz.Text = "*";
            btnMnoz.Font = new Font("Segoe UI", 14F);
            btnMnoz.UseVisualStyleBackColor = true;
            btnMnoz.Click += WybierzDzialanie;

            btn1.Name = "btn1";
            btn1.Location = new Point(12, 170);
            btn1.Size = new Size(68, 44);
            btn1.TabIndex = 9;
            btn1.Text = "1";
            btn1.Font = new Font("Segoe UI", 14F);
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += WpiszZnak;

            btn2.Name = "btn2";
            btn2.Location = new Point(88, 170);
            btn2.Size = new Size(68, 44);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.Font = new Font("Segoe UI", 14F);
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += WpiszZnak;

            btn3.Name = "btn3";
            btn3.Location = new Point(164, 170);
            btn3.Size = new Size(68, 44);
            btn3.TabIndex = 11;
            btn3.Text = "3";
            btn3.Font = new Font("Segoe UI", 14F);
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += WpiszZnak;

            btnMinus.Name = "btnMinus";
            btnMinus.Location = new Point(240, 170);
            btnMinus.Size = new Size(68, 44);
            btnMinus.TabIndex = 12;
            btnMinus.Text = "-";
            btnMinus.Font = new Font("Segoe UI", 14F);
            btnMinus.UseVisualStyleBackColor = true;
            btnMinus.Click += WybierzDzialanie;

            btn0.Name = "btn0";
            btn0.Location = new Point(12, 222);
            btn0.Size = new Size(68, 44);
            btn0.TabIndex = 13;
            btn0.Text = "0";
            btn0.Font = new Font("Segoe UI", 14F);
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += WpiszZnak;

            btnPrzecinek.Name = "btnPrzecinek";
            btnPrzecinek.Location = new Point(88, 222);
            btnPrzecinek.Size = new Size(68, 44);
            btnPrzecinek.TabIndex = 14;
            btnPrzecinek.Text = ",";
            btnPrzecinek.Font = new Font("Segoe UI", 14F);
            btnPrzecinek.UseVisualStyleBackColor = true;
            btnPrzecinek.Click += WpiszZnak;

            btnRowna.Name = "btnRowna";
            btnRowna.Location = new Point(164, 222);
            btnRowna.Size = new Size(68, 44);
            btnRowna.TabIndex = 15;
            btnRowna.Text = "=";
            btnRowna.Font = new Font("Segoe UI", 14F);
            btnRowna.UseVisualStyleBackColor = true;
            btnRowna.Click += Oblicz;

            btnPlus.Name = "btnPlus";
            btnPlus.Location = new Point(240, 222);
            btnPlus.Size = new Size(68, 44);
            btnPlus.TabIndex = 16;
            btnPlus.Text = "+";
            btnPlus.Font = new Font("Segoe UI", 14F);
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += WybierzDzialanie;

            btnC.Name = "btnC";
            btnC.Location = new Point(12, 274);
            btnC.Size = new Size(68, 37);
            btnC.TabIndex = 17;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += Wyczysc;

            btnUsunZnak.Name = "btnUsunZnak";
            btnUsunZnak.Location = new Point(88, 274);
            btnUsunZnak.Size = new Size(220, 37);
            btnUsunZnak.TabIndex = 18;
            btnUsunZnak.Text = "Usuń ostatni znak";
            btnUsunZnak.UseVisualStyleBackColor = true;
            btnUsunZnak.Click += UsunZnak;

            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(320, 325);
            Name = "Form1";
            Text = "Kalkulator";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Controls.Add(txtWyswietlacz);
            Controls.Add(btn7);
            Controls.Add(btn8);
            Controls.Add(btn9);
            Controls.Add(btnDziel);
            Controls.Add(btn4);
            Controls.Add(btn5);
            Controls.Add(btn6);
            Controls.Add(btnMnoz);
            Controls.Add(btn1);
            Controls.Add(btn2);
            Controls.Add(btn3);
            Controls.Add(btnMinus);
            Controls.Add(btn0);
            Controls.Add(btnPrzecinek);
            Controls.Add(btnRowna);
            Controls.Add(btnPlus);
            Controls.Add(btnC);
            Controls.Add(btnUsunZnak);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
