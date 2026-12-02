namespace Cadastro_Clientes.cs
{
    partial class frmRh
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
            lblNome = new Label();
            lblCpf = new Label();
            lblSalario = new Label();
            lblCargo = new Label();
            txtNome = new TextBox();
            txtCpf = new TextBox();
            txtSalario = new TextBox();
            label5 = new Label();
            cmbCargo = new ComboBox();
            btnCadastrar = new Button();
            dgvRh = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvRh).BeginInit();
            SuspendLayout();
            // 
            // lblNome
            // 
            lblNome.AutoSize = true;
            lblNome.Location = new Point(46, 157);
            lblNome.Name = "lblNome";
            lblNome.Size = new Size(53, 20);
            lblNome.TabIndex = 0;
            lblNome.Text = "Nome:";
            // 
            // lblCpf
            // 
            lblCpf.AutoSize = true;
            lblCpf.Location = new Point(46, 211);
            lblCpf.Name = "lblCpf";
            lblCpf.Size = new Size(36, 20);
            lblCpf.TabIndex = 1;
            lblCpf.Text = "CPF:";
            // 
            // lblSalario
            // 
            lblSalario.AutoSize = true;
            lblSalario.Location = new Point(46, 263);
            lblSalario.Name = "lblSalario";
            lblSalario.Size = new Size(58, 20);
            lblSalario.TabIndex = 2;
            lblSalario.Text = "Salario:";
            // 
            // lblCargo
            // 
            lblCargo.AutoSize = true;
            lblCargo.Location = new Point(46, 314);
            lblCargo.Name = "lblCargo";
            lblCargo.Size = new Size(52, 20);
            lblCargo.TabIndex = 3;
            lblCargo.Text = "Cargo:";
            // 
            // txtNome
            // 
            txtNome.Location = new Point(165, 157);
            txtNome.Name = "txtNome";
            txtNome.Size = new Size(125, 27);
            txtNome.TabIndex = 4;
            // 
            // txtCpf
            // 
            txtCpf.Location = new Point(165, 211);
            txtCpf.Name = "txtCpf";
            txtCpf.Size = new Size(125, 27);
            txtCpf.TabIndex = 5;
            // 
            // txtSalario
            // 
            txtSalario.Location = new Point(165, 263);
            txtSalario.Name = "txtSalario";
            txtSalario.Size = new Size(125, 27);
            txtSalario.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(35, 61);
            label5.Name = "label5";
            label5.Size = new Size(330, 25);
            label5.TabIndex = 8;
            label5.Text = "Recolha os dados do novo recrutador";
            // 
            // cmbCargo
            // 
            cmbCargo.FormattingEnabled = true;
            cmbCargo.Items.AddRange(new object[] { "FINANCEIRO", "RH", "TI" });
            cmbCargo.Location = new Point(152, 314);
            cmbCargo.Name = "cmbCargo";
            cmbCargo.Size = new Size(151, 28);
            cmbCargo.TabIndex = 9;
            cmbCargo.SelectedIndexChanged += cmbCargo_SelectedIndexChanged;
            // 
            // btnCadastrar
            // 
            btnCadastrar.Location = new Point(46, 359);
            btnCadastrar.Name = "btnCadastrar";
            btnCadastrar.Size = new Size(108, 64);
            btnCadastrar.TabIndex = 10;
            btnCadastrar.Text = "Cadastrar";
            btnCadastrar.UseVisualStyleBackColor = true;
            btnCadastrar.Click += btnCadastrar_Click;
            // 
            // dgvRh
            // 
            dgvRh.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRh.Location = new Point(333, 128);
            dgvRh.Name = "dgvRh";
            dgvRh.RowHeadersWidth = 51;
            dgvRh.Size = new Size(300, 295);
            dgvRh.TabIndex = 11;
            // 
            // frmRh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 450);
            Controls.Add(dgvRh);
            Controls.Add(btnCadastrar);
            Controls.Add(cmbCargo);
            Controls.Add(label5);
            Controls.Add(txtSalario);
            Controls.Add(txtCpf);
            Controls.Add(txtNome);
            Controls.Add(lblCargo);
            Controls.Add(lblSalario);
            Controls.Add(lblCpf);
            Controls.Add(lblNome);
            Name = "frmRh";
            Text = "frmRh";
            Load += frmRh_Load;
            ((System.ComponentModel.ISupportInitialize)dgvRh).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNome;
        private Label lblCpf;
        private Label lblSalario;
        private Label lblCargo;
        private TextBox txtNome;
        private TextBox txtCpf;
        private TextBox txtSalario;
        private Label label5;
        private ComboBox cmbCargo;
        private Button btnCadastrar;
        private DataGridView dgvRh;
    }
}