namespace projetocalculadora
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtResultado = new TextBox();
            btnZero = new Button();
            btnUm = new Button();
            btnDois = new Button();
            btnTres = new Button();
            btnQuatro = new Button();
            btnCinco = new Button();
            btnSeis = new Button();
            btnSete = new Button();
            btnOito = new Button();
            btnNove = new Button();
            btnVirgula = new Button();
            btnIgual = new Button();
            btnDiv = new Button();
            btnMulti = new Button();
            btnMenos = new Button();
            btnSoma = new Button();
            btnC = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtResultado
            // 
            txtResultado.Location = new Point(7, 21);
            txtResultado.Name = "txtResultado";
            txtResultado.ReadOnly = true;
            txtResultado.Size = new Size(330, 27);
            txtResultado.TabIndex = 0;
            txtResultado.TextAlign = HorizontalAlignment.Right;
            txtResultado.TextChanged += textBox1_TextChanged;
            // 
            // btnZero
            // 
            btnZero.BackColor = Color.Azure;
            btnZero.Font = new Font("Segoe MDL2 Assets", 9F);
            btnZero.Location = new Point(91, 384);
            btnZero.Name = "btnZero";
            btnZero.Size = new Size(78, 78);
            btnZero.TabIndex = 1;
            btnZero.Text = "0";
            btnZero.UseVisualStyleBackColor = false;
            btnZero.Click += btnZero_Click;
            // 
            // btnUm
            // 
            btnUm.BackColor = Color.Azure;
            btnUm.Font = new Font("Segoe MDL2 Assets", 9F);
            btnUm.Location = new Point(7, 300);
            btnUm.Name = "btnUm";
            btnUm.Size = new Size(78, 78);
            btnUm.TabIndex = 2;
            btnUm.Text = "1";
            btnUm.UseVisualStyleBackColor = false;
            btnUm.Click += btnUm_Click;
            // 
            // btnDois
            // 
            btnDois.BackColor = Color.Azure;
            btnDois.Font = new Font("Segoe MDL2 Assets", 9F);
            btnDois.Location = new Point(91, 300);
            btnDois.Name = "btnDois";
            btnDois.Size = new Size(78, 78);
            btnDois.TabIndex = 3;
            btnDois.Text = "2";
            btnDois.UseVisualStyleBackColor = false;
            btnDois.Click += btnDois_Click;
            // 
            // btnTres
            // 
            btnTres.BackColor = Color.Azure;
            btnTres.Font = new Font("Segoe MDL2 Assets", 9F);
            btnTres.Location = new Point(175, 300);
            btnTres.Name = "btnTres";
            btnTres.Size = new Size(78, 78);
            btnTres.TabIndex = 4;
            btnTres.Text = "3";
            btnTres.UseVisualStyleBackColor = false;
            btnTres.Click += btnTres_Click;
            // 
            // btnQuatro
            // 
            btnQuatro.BackColor = Color.Azure;
            btnQuatro.Font = new Font("Segoe MDL2 Assets", 9F);
            btnQuatro.Location = new Point(7, 216);
            btnQuatro.Name = "btnQuatro";
            btnQuatro.Size = new Size(78, 78);
            btnQuatro.TabIndex = 5;
            btnQuatro.Text = "4";
            btnQuatro.UseVisualStyleBackColor = false;
            btnQuatro.Click += btnQuatro_Click;
            // 
            // btnCinco
            // 
            btnCinco.BackColor = Color.Azure;
            btnCinco.Font = new Font("Segoe MDL2 Assets", 9F);
            btnCinco.Location = new Point(91, 216);
            btnCinco.Name = "btnCinco";
            btnCinco.Size = new Size(78, 78);
            btnCinco.TabIndex = 6;
            btnCinco.Text = "5";
            btnCinco.UseVisualStyleBackColor = false;
            btnCinco.Click += btnCinco_Click;
            // 
            // btnSeis
            // 
            btnSeis.BackColor = Color.Azure;
            btnSeis.Font = new Font("Segoe MDL2 Assets", 9F);
            btnSeis.Location = new Point(175, 216);
            btnSeis.Name = "btnSeis";
            btnSeis.Size = new Size(78, 78);
            btnSeis.TabIndex = 7;
            btnSeis.Text = "6";
            btnSeis.UseVisualStyleBackColor = false;
            btnSeis.Click += btnSeis_Click;
            // 
            // btnSete
            // 
            btnSete.BackColor = Color.Azure;
            btnSete.Font = new Font("Segoe MDL2 Assets", 9F);
            btnSete.Location = new Point(7, 132);
            btnSete.Name = "btnSete";
            btnSete.Size = new Size(78, 78);
            btnSete.TabIndex = 8;
            btnSete.Text = "7";
            btnSete.UseVisualStyleBackColor = false;
            btnSete.Click += btnSete_Click;
            // 
            // btnOito
            // 
            btnOito.BackColor = Color.Azure;
            btnOito.Font = new Font("Segoe MDL2 Assets", 9F);
            btnOito.Location = new Point(91, 132);
            btnOito.Name = "btnOito";
            btnOito.Size = new Size(78, 78);
            btnOito.TabIndex = 9;
            btnOito.Text = "8";
            btnOito.UseVisualStyleBackColor = false;
            btnOito.Click += btnOito_Click;
            // 
            // btnNove
            // 
            btnNove.BackColor = Color.Azure;
            btnNove.Font = new Font("Segoe MDL2 Assets", 9F);
            btnNove.Location = new Point(175, 132);
            btnNove.Name = "btnNove";
            btnNove.Size = new Size(78, 78);
            btnNove.TabIndex = 10;
            btnNove.Text = "9";
            btnNove.UseVisualStyleBackColor = false;
            btnNove.Click += btnNove_Click;
            // 
            // btnVirgula
            // 
            btnVirgula.BackColor = Color.Azure;
            btnVirgula.Font = new Font("Segoe MDL2 Assets", 9F);
            btnVirgula.Location = new Point(7, 384);
            btnVirgula.Name = "btnVirgula";
            btnVirgula.Size = new Size(78, 78);
            btnVirgula.TabIndex = 11;
            btnVirgula.Text = ",";
            btnVirgula.UseVisualStyleBackColor = false;
            btnVirgula.Click += btnVirgula_Click;
            // 
            // btnIgual
            // 
            btnIgual.BackColor = Color.Azure;
            btnIgual.Font = new Font("Segoe MDL2 Assets", 9F);
            btnIgual.Location = new Point(175, 384);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(78, 78);
            btnIgual.TabIndex = 12;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = false;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnDiv
            // 
            btnDiv.BackColor = Color.Azure;
            btnDiv.Font = new Font("Segoe MDL2 Assets", 9F);
            btnDiv.Location = new Point(259, 132);
            btnDiv.Name = "btnDiv";
            btnDiv.Size = new Size(78, 78);
            btnDiv.TabIndex = 13;
            btnDiv.Text = "/";
            btnDiv.UseVisualStyleBackColor = false;
            btnDiv.Click += btnDiv_Click;
            // 
            // btnMulti
            // 
            btnMulti.BackColor = Color.Azure;
            btnMulti.Font = new Font("Segoe MDL2 Assets", 9F);
            btnMulti.Location = new Point(259, 216);
            btnMulti.Name = "btnMulti";
            btnMulti.Size = new Size(78, 78);
            btnMulti.TabIndex = 14;
            btnMulti.Text = "X";
            btnMulti.UseVisualStyleBackColor = false;
            btnMulti.Click += btnMulti_Click;
            // 
            // btnMenos
            // 
            btnMenos.BackColor = Color.Azure;
            btnMenos.Font = new Font("Segoe MDL2 Assets", 9F);
            btnMenos.Location = new Point(259, 300);
            btnMenos.Name = "btnMenos";
            btnMenos.Size = new Size(78, 78);
            btnMenos.TabIndex = 15;
            btnMenos.Text = "-";
            btnMenos.UseVisualStyleBackColor = false;
            btnMenos.Click += btnMenos_Click;
            // 
            // btnSoma
            // 
            btnSoma.BackColor = Color.Azure;
            btnSoma.Font = new Font("Segoe MDL2 Assets", 9F);
            btnSoma.Location = new Point(259, 384);
            btnSoma.Name = "btnSoma";
            btnSoma.Size = new Size(78, 78);
            btnSoma.TabIndex = 16;
            btnSoma.Text = "+";
            btnSoma.UseVisualStyleBackColor = false;
            btnSoma.Click += btnSoma_Click;
            // 
            // btnC
            // 
            btnC.BackColor = Color.Azure;
            btnC.Font = new Font("Segoe MDL2 Assets", 9F);
            btnC.Location = new Point(7, 88);
            btnC.Name = "btnC";
            btnC.Size = new Size(74, 38);
            btnC.TabIndex = 17;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = false;
            btnC.Click += btnC_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(31, 24);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 18;
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(349, 474);
            Controls.Add(label1);
            Controls.Add(btnC);
            Controls.Add(btnSoma);
            Controls.Add(btnMenos);
            Controls.Add(btnMulti);
            Controls.Add(btnDiv);
            Controls.Add(btnIgual);
            Controls.Add(btnVirgula);
            Controls.Add(btnNove);
            Controls.Add(btnOito);
            Controls.Add(btnSete);
            Controls.Add(btnSeis);
            Controls.Add(btnCinco);
            Controls.Add(btnQuatro);
            Controls.Add(btnTres);
            Controls.Add(btnDois);
            Controls.Add(btnUm);
            Controls.Add(btnZero);
            Controls.Add(txtResultado);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtResultado;
        private Button btnZero;
        private Button btnUm;
        private Button btnDois;
        private Button btnTres;
        private Button btnQuatro;
        private Button btnCinco;
        private Button btnSeis;
        private Button btnSete;
        private Button btnOito;
        private Button btnNove;
        private Button btnVirgula;
        private Button btnIgual;
        private Button btnDiv;
        private Button btnMulti;
        private Button btnMenos;
        private Button btnSoma;
        private Button btnC;
        private Label label1;
    }
}
