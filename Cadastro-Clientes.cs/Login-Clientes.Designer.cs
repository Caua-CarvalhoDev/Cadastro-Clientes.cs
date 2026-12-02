namespace Cadastro_Clientes.cs
{
    partial class Login_Clientes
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
            lblLoginEmail = new Label();
            lblLoginSenha = new Label();
            btnLogin = new Button();
            txtLogEmail = new TextBox();
            txtLoginSenha = new TextBox();
            label = new Label();
            SuspendLayout();
            // 
            // lblLoginEmail
            // 
            lblLoginEmail.AutoSize = true;
            lblLoginEmail.Location = new Point(53, 75);
            lblLoginEmail.Name = "lblLoginEmail";
            lblLoginEmail.Size = new Size(52, 20);
            lblLoginEmail.TabIndex = 0;
            lblLoginEmail.Text = "E-mail";
            // 
            // lblLoginSenha
            // 
            lblLoginSenha.AutoSize = true;
            lblLoginSenha.Location = new Point(53, 146);
            lblLoginSenha.Name = "lblLoginSenha";
            lblLoginSenha.Size = new Size(52, 20);
            lblLoginSenha.TabIndex = 1;
            lblLoginSenha.Text = "Senha:";
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(43, 218);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(81, 65);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // txtLogEmail
            // 
            txtLogEmail.Location = new Point(141, 75);
            txtLogEmail.Name = "txtLogEmail";
            txtLogEmail.Size = new Size(140, 27);
            txtLogEmail.TabIndex = 3;
            // 
            // txtLoginSenha
            // 
            txtLoginSenha.Location = new Point(141, 139);
            txtLoginSenha.Name = "txtLoginSenha";
            txtLoginSenha.Size = new Size(140, 27);
            txtLoginSenha.TabIndex = 4;
            // 
            // label
            // 
            label.AutoSize = true;
            label.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label.Location = new Point(43, 19);
            label.Name = "label";
            label.Size = new Size(313, 28);
            label.TabIndex = 5;
            label.Text = "Digite seu email e senha abaixo";
            // 
            // Login_Clientes
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(493, 382);
            Controls.Add(label);
            Controls.Add(txtLoginSenha);
            Controls.Add(txtLogEmail);
            Controls.Add(btnLogin);
            Controls.Add(lblLoginSenha);
            Controls.Add(lblLoginEmail);
            Name = "Login_Clientes";
            Text = "Login_Clientes";
            Load += Login_Clientes_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLoginEmail;
        private Label lblLoginSenha;
        private Button btnLogin;
        private TextBox txtLogEmail;
        private TextBox txtLoginSenha;
        private Label label;
    }
}