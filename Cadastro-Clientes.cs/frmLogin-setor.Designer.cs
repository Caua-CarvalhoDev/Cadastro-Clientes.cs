namespace Cadastro_Clientes.cs
{
    partial class frmLogin_setor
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
            email = new Label();
            senha = new Label();
            txtEmailSetor = new TextBox();
            txtSenhaSetor = new TextBox();
            btnEntrar = new Button();
            lblSetor = new Label();
            SuspendLayout();
            // 
            // email
            // 
            email.AutoSize = true;
            email.Location = new Point(66, 80);
            email.Name = "email";
            email.Size = new Size(52, 20);
            email.TabIndex = 0;
            email.Text = "E-mail";
            // 
            // senha
            // 
            senha.AutoSize = true;
            senha.Location = new Point(66, 126);
            senha.Name = "senha";
            senha.Size = new Size(52, 20);
            senha.TabIndex = 1;
            senha.Text = "Senha:";
            // 
            // txtEmailSetor
            // 
            txtEmailSetor.Location = new Point(164, 80);
            txtEmailSetor.Name = "txtEmailSetor";
            txtEmailSetor.Size = new Size(125, 27);
            txtEmailSetor.TabIndex = 2;
            // 
            // txtSenhaSetor
            // 
            txtSenhaSetor.Location = new Point(164, 123);
            txtSenhaSetor.Name = "txtSenhaSetor";
            txtSenhaSetor.Size = new Size(125, 27);
            txtSenhaSetor.TabIndex = 3;
            // 
            // btnEntrar
            // 
            btnEntrar.Location = new Point(66, 185);
            btnEntrar.Name = "btnEntrar";
            btnEntrar.Size = new Size(94, 73);
            btnEntrar.TabIndex = 4;
            btnEntrar.Text = "Entrar";
            btnEntrar.UseVisualStyleBackColor = true;
            btnEntrar.Click += btnEntrar_Click;
            // 
            // lblSetor
            // 
            lblSetor.AutoSize = true;
            lblSetor.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSetor.Location = new Point(12, 9);
            lblSetor.Name = "lblSetor";
            lblSetor.Size = new Size(617, 28);
            lblSetor.TabIndex = 5;
            lblSetor.Text = "Digite seu e-mail e senha do seu setor abaixo para fazer o login";
            // 
            // frmLogin_setor
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(621, 270);
            Controls.Add(lblSetor);
            Controls.Add(btnEntrar);
            Controls.Add(txtSenhaSetor);
            Controls.Add(txtEmailSetor);
            Controls.Add(senha);
            Controls.Add(email);
            Name = "frmLogin_setor";
            Text = "frmLogin_setor";
            Load += frmLogin_setor_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label email;
        private Label senha;
        private TextBox txtEmailSetor;
        private TextBox txtSenhaSetor;
        private Button btnEntrar;
        private Label lblSetor;
    }
}