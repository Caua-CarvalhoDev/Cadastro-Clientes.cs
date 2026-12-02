namespace Cadastro_Clientes.cs
{
    partial class frmFinanceiro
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
            dgvFaturamento = new DataGridView();
            colData = new DataGridViewTextBoxColumn();
            colValor = new DataGridViewTextBoxColumn();
            dia = new Label();
            mes = new Label();
            ano = new Label();
            btnCalcular = new Button();
            txtDia = new TextBox();
            txtMes = new TextBox();
            txtAno = new TextBox();
            dateTimePicker1 = new DateTimePicker();
            txtValor = new TextBox();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvFaturamento).BeginInit();
            SuspendLayout();
            // 
            // dgvFaturamento
            // 
            dgvFaturamento.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFaturamento.Columns.AddRange(new DataGridViewColumn[] { colData, colValor });
            dgvFaturamento.Location = new Point(272, 300);
            dgvFaturamento.Name = "dgvFaturamento";
            dgvFaturamento.RowHeadersWidth = 51;
            dgvFaturamento.Size = new Size(416, 208);
            dgvFaturamento.TabIndex = 0;
            dgvFaturamento.CellContentClick += dgvFaturamento_CellContentClick;
            // 
            // colData
            // 
            colData.HeaderText = "Data";
            colData.MinimumWidth = 6;
            colData.Name = "colData";
            colData.Width = 125;
            // 
            // colValor
            // 
            colValor.HeaderText = "Faturamento";
            colValor.MinimumWidth = 6;
            colValor.Name = "colValor";
            colValor.Width = 125;
            // 
            // dia
            // 
            dia.AutoSize = true;
            dia.Location = new Point(60, 61);
            dia.Name = "dia";
            dia.Size = new Size(142, 20);
            dia.TabIndex = 1;
            dia.Text = "Faturamento do dia:";
            // 
            // mes
            // 
            mes.AutoSize = true;
            mes.Location = new Point(60, 99);
            mes.Name = "mes";
            mes.Size = new Size(148, 20);
            mes.TabIndex = 2;
            mes.Text = "Faturamento do mês:";
            // 
            // ano
            // 
            ano.AutoSize = true;
            ano.Location = new Point(62, 144);
            ano.Name = "ano";
            ano.Size = new Size(146, 20);
            ano.TabIndex = 3;
            ano.Text = "Faturamento do ano:";
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(45, 321);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(140, 143);
            btnCalcular.TabIndex = 4;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtDia
            // 
            txtDia.Location = new Point(231, 54);
            txtDia.Name = "txtDia";
            txtDia.Size = new Size(125, 27);
            txtDia.TabIndex = 5;
            // 
            // txtMes
            // 
            txtMes.Location = new Point(231, 92);
            txtMes.Name = "txtMes";
            txtMes.Size = new Size(125, 27);
            txtMes.TabIndex = 6;
            // 
            // txtAno
            // 
            txtAno.Location = new Point(231, 141);
            txtAno.Name = "txtAno";
            txtAno.Size = new Size(125, 27);
            txtAno.TabIndex = 7;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(4, 4);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(289, 27);
            dateTimePicker1.TabIndex = 9;
            // 
            // txtValor
            // 
            txtValor.Location = new Point(231, 194);
            txtValor.Name = "txtValor";
            txtValor.Size = new Size(125, 27);
            txtValor.TabIndex = 10;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(135, 201);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(45, 20);
            lblTotal.TabIndex = 11;
            lblTotal.Text = "Total:";
            // 
            // frmFinanceiro
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(780, 536);
            Controls.Add(lblTotal);
            Controls.Add(txtValor);
            Controls.Add(dateTimePicker1);
            Controls.Add(txtAno);
            Controls.Add(txtMes);
            Controls.Add(txtDia);
            Controls.Add(btnCalcular);
            Controls.Add(ano);
            Controls.Add(mes);
            Controls.Add(dia);
            Controls.Add(dgvFaturamento);
            Name = "frmFinanceiro";
            Text = " ";
            Load += frmFinanceiro_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFaturamento).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvFaturamento;
        private Label dia;
        private Label mes;
        private Label ano;
        private Button btnCalcular;
        private TextBox txtDia;
        private TextBox txtMes;
        private TextBox txtAno;
        private DateTimePicker dateTimePicker1;
        private TextBox txtValor;
        private Label lblTotal;
        private DataGridViewTextBoxColumn colData;
        private DataGridViewTextBoxColumn colValor;
    }
}