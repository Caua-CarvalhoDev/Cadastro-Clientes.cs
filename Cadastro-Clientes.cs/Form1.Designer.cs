namespace Cadastro_Clientes.cs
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
            btnCadastrar = new Button();
            lblemail = new Label();
            lblSenha = new Label();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            label1 = new Label();
            btnEntrarLogin = new Button();
            SuspendLayout();
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(21, 197);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(94, 62);
            btnCadastrar.TabIndex = 0;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // lblemail
            // 
            lblemail.AutoSize = true;
            lblemail.Location = new Point(33, 60);
            lblemail.Name = "lblemail";
            lblemail.Size = new Size(55, 20);
            lblemail.TabIndex = 1;
            lblemail.Text = "E-mail:";
            // 
            // lblSenha
            // 
            lblSenha.AutoSize = true;
            lblSenha.Location = new Point(33, 106);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(52, 20);
            lblSenha.TabIndex = 2;
            lblSenha.Text = "Senha:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(124, 57);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(143, 27);
            txtEmail.TabIndex = 3;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(124, 106);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(143, 27);
            txtSenha.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(146, 218);
            label1.Name = "label1";
            label1.Size = new Size(206, 20);
            label1.TabIndex = 5;
            label1.Text = "Já tenho Cadastro Clique aqui";
            // 
            // btnEntrarLogin
            // 
            btnEntrarLogin.Location = new Point(352, 214);
            btnEntrarLogin.Name = "btnEntrarLogin";
            btnEntrarLogin.Size = new Size(94, 29);
            btnEntrarLogin.TabIndex = 6;
            btnEntrarLogin.Text = "Fazer Login";
            btnEntrarLogin.UseVisualStyleBackColor = true;
            btnEntrarLogin.Click += btnEntrarLogin_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(458, 353);
            Controls.Add(btnEntrarLogin);
            Controls.Add(label1);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(lblSenha);
            Controls.Add(lblemail);
            Controls.Add(btnCadastrar);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCadastrar;
        private Label lblemail;
        private Label lblSenha;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private Label label1;
        private Button btnEntrarLogin;
    }
}
