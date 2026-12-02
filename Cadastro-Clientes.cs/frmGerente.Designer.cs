namespace Cadastro_Clientes.cs
{
    partial class frmGerente
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFinanceiro = new Label();
            lblRh = new Label();
            LblTi = new Label();
            txtFinanceiroEmail = new TextBox();
            txtRhEmail = new TextBox();
            txtTiEmail = new TextBox();
            txtFinanceiroSenha = new TextBox();
            txtRhSenha = new TextBox();
            TxtTiSenha = new TextBox();
            lblEmail = new Label();
            lblSenha = new Label();
            btnCdsFnr = new Button();
            btnFinanceiro = new Button();
            btnRh = new Button();
            btnTi = new Button();
            SuspendLayout();
            // 
            // lblFinanceiro
            // 
            lblFinanceiro.AutoSize = true;
            lblFinanceiro.Location = new Point(42, 53);
            lblFinanceiro.Name = "lblFinanceiro";
            lblFinanceiro.Size = new Size(80, 20);
            lblFinanceiro.TabIndex = 0;
            lblFinanceiro.Text = "Financeiro:";
            // 
            // lblRh
            // 
            lblRh.AutoSize = true;
            lblRh.Location = new Point(70, 99);
            lblRh.Name = "lblRh";
            lblRh.Size = new Size(32, 20);
            lblRh.TabIndex = 1;
            lblRh.Text = "RH:";
            // 
            // LblTi
            // 
            LblTi.AutoSize = true;
            LblTi.Location = new Point(70, 155);
            LblTi.Name = "LblTi";
            LblTi.Size = new Size(24, 20);
            LblTi.TabIndex = 2;
            LblTi.Text = "TI:";
            // 
            // txtFinanceiroEmail
            // 
            txtFinanceiroEmail.Location = new Point(137, 53);
            txtFinanceiroEmail.Name = "txtFinanceiroEmail";
            txtFinanceiroEmail.Size = new Size(125, 27);
            txtFinanceiroEmail.TabIndex = 3;
            // 
            // txtRhEmail
            // 
            txtRhEmail.Location = new Point(137, 99);
            txtRhEmail.Name = "txtRhEmail";
            txtRhEmail.Size = new Size(125, 27);
            txtRhEmail.TabIndex = 4;
            // 
            // txtTiEmail
            // 
            txtTiEmail.Location = new Point(137, 148);
            txtTiEmail.Name = "txtTiEmail";
            txtTiEmail.Size = new Size(125, 27);
            txtTiEmail.TabIndex = 5;
            // 
            // txtFinanceiroSenha
            // 
            txtFinanceiroSenha.Location = new Point(329, 50);
            txtFinanceiroSenha.Name = "txtFinanceiroSenha";
            txtFinanceiroSenha.Size = new Size(125, 27);
            txtFinanceiroSenha.TabIndex = 6;
            txtFinanceiroSenha.TextChanged += textBox4_TextChanged;
            // 
            // txtRhSenha
            // 
            txtRhSenha.Location = new Point(329, 99);
            txtRhSenha.Name = "txtRhSenha";
            txtRhSenha.Size = new Size(125, 27);
            txtRhSenha.TabIndex = 7;
            // 
            // TxtTiSenha
            // 
            TxtTiSenha.Location = new Point(329, 152);
            TxtTiSenha.Name = "TxtTiSenha";
            TxtTiSenha.Size = new Size(125, 27);
            TxtTiSenha.TabIndex = 8;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(166, 20);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(52, 20);
            lblEmail.TabIndex = 9;
            lblEmail.Text = "E-mail";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(361, 20);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(52, 20);
            lblSenha.TabIndex = 10;
            lblSenha.Text = "Senha:";
            // 
            // btnCdsFnr
            // 
            btnCdsFnr.Location = new Point(242, 208);
            btnCdsFnr.Name = "btnCdsFnr";
            btnCdsFnr.Size = new Size(94, 66);
            btnCdsFnr.TabIndex = 11;
            btnCdsFnr.Text = "Cadastar Funcionario";
            btnCdsFnr.UseVisualStyleBackColor = true;
            btnCdsFnr.Click += btnCdsFnr_Click;
            // 
            // btnFinanceiro
            // 
            btnFinanceiro.Location = new Point(481, 53);
            btnFinanceiro.Name = "btnFinanceiro";
            btnFinanceiro.Size = new Size(129, 29);
            btnFinanceiro.TabIndex = 12;
            btnFinanceiro.Text = "Entrar Financeiro";
            btnFinanceiro.UseVisualStyleBackColor = true;
            btnFinanceiro.Click += btnFinanceiro_Click;
            // 
            // btnRh
            // 
            btnRh.Location = new Point(481, 99);
            btnRh.Name = "btnRh";
            btnRh.Size = new Size(94, 29);
            btnRh.TabIndex = 13;
            btnRh.Text = "Entrar RH";
            btnRh.UseVisualStyleBackColor = true;
            btnRh.Click += btnRh_Click;
            // 
            // btnTi
            // 
            btnTi.Location = new Point(481, 155);
            btnTi.Name = "btnTi";
            btnTi.Size = new Size(94, 29);
            btnTi.TabIndex = 14;
            btnTi.Text = "Entrar TI";
            btnTi.UseVisualStyleBackColor = true;
            btnTi.Click += btnTi_Click;
            // 
            // frmGerente
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(649, 450);
            Controls.Add(btnTi);
            Controls.Add(btnRh);
            Controls.Add(btnFinanceiro);
            Controls.Add(btnCdsFnr);
            Controls.Add(lblSenha);
            Controls.Add(lblEmail);
            Controls.Add(TxtTiSenha);
            Controls.Add(txtRhSenha);
            Controls.Add(txtFinanceiroSenha);
            Controls.Add(txtTiEmail);
            Controls.Add(txtRhEmail);
            Controls.Add(txtFinanceiroEmail);
            Controls.Add(LblTi);
            Controls.Add(lblRh);
            Controls.Add(lblFinanceiro);
            Name = "frmGerente";
            Text = "frmGerente";
            Load += frmGerente_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFinanceiro;
        private Label lblRh;
        private Label LblTi;
        private TextBox txtFinanceiroEmail;
        private TextBox txtRhEmail;
        private TextBox txtTiEmail;
        private TextBox txtFinanceiroSenha;
        private TextBox txtRhSenha;
        private TextBox TxtTiSenha;
        private Label lblEmail;
        private Label lblSenha;
        private Button btnCdsFnr;
        private Button btnFinanceiro;
        private Button btnRh;
        private Button btnTi;
    }
}