namespace Cadastro_Clientes.cs
{
    partial class frmTi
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
            txtDescricao = new TextBox();
            cmbSetor = new ComboBox();
            cmbPrioridade = new ComboBox();
            cmbStatus = new ComboBox();
            txtSolicitante = new TextBox();
            cmbTipo = new ComboBox();
            dgvChamados = new DataGridView();
            btnAbrirChamado = new Button();
            btnAtualizarStatus = new Button();
            lblChamado = new Label();
            lblDescricao = new Label();
            lblSetor = new Label();
            lblPrioridade = new Label();
            lblStatus = new Label();
            lblTipo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvChamados).BeginInit();
            SuspendLayout();
            // 
            // txtDescricao
            // 
            txtDescricao.Location = new Point(166, 72);
            txtDescricao.Multiline = true;
            txtDescricao.Name = "txtDescricao";
            txtDescricao.Size = new Size(125, 34);
            txtDescricao.TabIndex = 0;
            // 
            // cmbSetor
            // 
            cmbSetor.FormattingEnabled = true;
            cmbSetor.Items.AddRange(new object[] { "RH", "Financeiro", "Gerencia", "TI" });
            cmbSetor.Location = new Point(157, 132);
            cmbSetor.Name = "cmbSetor";
            cmbSetor.Size = new Size(151, 28);
            cmbSetor.TabIndex = 1;
            // 
            // cmbPrioridade
            // 
            cmbPrioridade.FormattingEnabled = true;
            cmbPrioridade.Items.AddRange(new object[] { "Baixa", "Média", "Alta" });
            cmbPrioridade.Location = new Point(157, 189);
            cmbPrioridade.Name = "cmbPrioridade";
            cmbPrioridade.Size = new Size(151, 28);
            cmbPrioridade.TabIndex = 2;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Items.AddRange(new object[] { "Aberto", "Em andamento", "Resolvido" });
            cmbStatus.Location = new Point(157, 266);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(151, 28);
            cmbStatus.TabIndex = 3;
            // 
            // txtSolicitante
            // 
            txtSolicitante.Location = new Point(166, 12);
            txtSolicitante.Name = "txtSolicitante";
            txtSolicitante.Size = new Size(125, 27);
            txtSolicitante.TabIndex = 4;
            // 
            // cmbTipo
            // 
            cmbTipo.FormattingEnabled = true;
            cmbTipo.Items.AddRange(new object[] { "Hardware", "Software", "Rede", "Acesso/senha", "Impressora", "Outros" });
            cmbTipo.Location = new Point(157, 329);
            cmbTipo.Name = "cmbTipo";
            cmbTipo.Size = new Size(151, 28);
            cmbTipo.TabIndex = 5;
            // 
            // dgvChamados
            // 
            dgvChamados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvChamados.Location = new Point(379, 63);
            dgvChamados.Name = "dgvChamados";
            dgvChamados.RowHeadersWidth = 51;
            dgvChamados.Size = new Size(442, 188);
            dgvChamados.TabIndex = 6;
            // 
            // btnAbrirChamado
            // 
            btnAbrirChamado.BackColor = Color.PaleTurquoise;
            btnAbrirChamado.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAbrirChamado.Location = new Point(424, 308);
            btnAbrirChamado.Name = "btnAbrirChamado";
            btnAbrirChamado.Size = new Size(111, 101);
            btnAbrirChamado.TabIndex = 7;
            btnAbrirChamado.Text = "Salvar  Chamado";
            btnAbrirChamado.UseVisualStyleBackColor = false;
            btnAbrirChamado.Click += btnAbrirChamado_Click;
            // 
            // btnAtualizarStatus
            // 
            btnAtualizarStatus.BackColor = Color.PaleTurquoise;
            btnAtualizarStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            btnAtualizarStatus.Location = new Point(563, 307);
            btnAtualizarStatus.Name = "btnAtualizarStatus";
            btnAtualizarStatus.Size = new Size(110, 102);
            btnAtualizarStatus.TabIndex = 8;
            btnAtualizarStatus.Text = "Mudar status do chamado selecionado";
            btnAtualizarStatus.UseVisualStyleBackColor = false;
            btnAtualizarStatus.Click += btnAtualizarStatus_Click;
            // 
            // lblChamado
            // 
            lblChamado.AutoSize = true;
            lblChamado.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblChamado.Location = new Point(33, 19);
            lblChamado.Name = "lblChamado";
            lblChamado.Size = new Size(91, 23);
            lblChamado.TabIndex = 9;
            lblChamado.Text = "Chamado:";
            // 
            // lblDescricao
            // 
            lblDescricao.AutoSize = true;
            lblDescricao.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDescricao.Location = new Point(33, 79);
            lblDescricao.Name = "lblDescricao";
            lblDescricao.Size = new Size(91, 23);
            lblDescricao.TabIndex = 10;
            lblDescricao.Text = "Descrição:";
            // 
            // lblSetor
            // 
            lblSetor.AutoSize = true;
            lblSetor.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSetor.Location = new Point(33, 140);
            lblSetor.Name = "lblSetor";
            lblSetor.Size = new Size(59, 23);
            lblSetor.TabIndex = 11;
            lblSetor.Text = "Setor:";
            // 
            // lblPrioridade
            // 
            lblPrioridade.AutoSize = true;
            lblPrioridade.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPrioridade.Location = new Point(33, 197);
            lblPrioridade.Name = "lblPrioridade";
            lblPrioridade.Size = new Size(99, 23);
            lblPrioridade.TabIndex = 12;
            lblPrioridade.Text = "Prioridade:";
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatus.Location = new Point(33, 274);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(65, 23);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status:";
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTipo.Location = new Point(33, 337);
            lblTipo.Name = "lblTipo";
            lblTipo.Size = new Size(51, 23);
            lblTipo.TabIndex = 14;
            lblTipo.Text = "Tipo:";
            // 
            // frmTi
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(851, 450);
            Controls.Add(lblTipo);
            Controls.Add(lblStatus);
            Controls.Add(lblPrioridade);
            Controls.Add(lblSetor);
            Controls.Add(lblDescricao);
            Controls.Add(lblChamado);
            Controls.Add(btnAtualizarStatus);
            Controls.Add(btnAbrirChamado);
            Controls.Add(dgvChamados);
            Controls.Add(cmbTipo);
            Controls.Add(txtSolicitante);
            Controls.Add(cmbStatus);
            Controls.Add(cmbPrioridade);
            Controls.Add(cmbSetor);
            Controls.Add(txtDescricao);
            Name = "frmTi";
            Text = "frmTi";
            Load += frmTi_Load;
            ((System.ComponentModel.ISupportInitialize)dgvChamados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtDescricao;
        private ComboBox cmbSetor;
        private ComboBox cmbPrioridade;
        private ComboBox cmbStatus;
        private TextBox txtSolicitante;
        private ComboBox cmbTipo;
        private DataGridView dgvChamados;
        private Button btnAbrirChamado;
        private Button btnAtualizarStatus;
        private Label lblChamado;
        private Label lblDescricao;
        private Label lblSetor;
        private Label lblPrioridade;
        private Label lblStatus;
        private Label lblTipo;
    }
}