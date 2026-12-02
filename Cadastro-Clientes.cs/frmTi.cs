using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Text;
using System.Windows.Forms;

namespace Cadastro_Clientes.cs
{
    public partial class frmTi : Form
    {
        public frmTi()
        {
            InitializeComponent();
        }

        private void btnAbrirChamado_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSolicitante.Text) ||
                string.IsNullOrWhiteSpace(txtDescricao.Text) ||
                string.IsNullOrWhiteSpace(cmbPrioridade.Text) ||
                string.IsNullOrWhiteSpace(cmbSetor.Text) ||
                string.IsNullOrWhiteSpace(cmbTipo.Text))
            {
                MessageBox.Show("Preencha todos os campos.", "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;

            }

            string sqlInsert = @"
                INSERT INTO Chamados (Solicitante, Descricao, Prioridade, Setor, Tipo)
                VALUES (@Solicitante, @Descricao, @Prioridade, @Setor, @Tipo)";

            try
            {

                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlCommand command = new SqlCommand(sqlInsert, conexao))
                {
                    command.Parameters.AddWithValue("@Solicitante", txtSolicitante.Text);
                    command.Parameters.AddWithValue("@Descricao", txtDescricao.Text);
                    command.Parameters.AddWithValue("@Prioridade", cmbPrioridade.Text);
                    command.Parameters.AddWithValue("@Setor", cmbSetor.Text);
                    command.Parameters.AddWithValue("@Tipo", cmbTipo.Text);

                    if (conexao.State != ConnectionState.Open)
                    {
                        conexao.Open();
                    }

                    command.ExecuteNonQuery();
                }

                MessageBox.Show("Chamado aberto  com sucesso!", "Sucesso",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparCapos();
                CarregarChamados();



            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao abrir o chamado:\n" + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void CarregarChamados()
        {
            string sqlSelect = @"SELECT Id, Solicitante, Setor, Tipo, Prioridade,
                            Descricao, Status, DataAbertura
                     FROM Chamados
                     ORDER BY DataAbertura DESC";


            try
            {
                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlDataAdapter adaptador = new SqlDataAdapter(sqlSelect, conexao))
                {
                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);
                    dgvChamados.DataSource = tabela;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os chamados:\n" + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void frmTi_Load(object sender, EventArgs e)
        {
            CarregarChamados();
        }

        private void btnAtualizarStatus_Click(object sender, EventArgs e)
        {
            if(dgvChamados.SelectedRows.Count == 0 || string.IsNullOrWhiteSpace(cmbStatus.Text))
{
                MessageBox.Show("Selecione um chamado e um status.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            dgvChamados.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvChamados.ReadOnly = true;
            dgvChamados.AllowUserToAddRows = false;

            int id = Convert.ToInt32(dgvChamados.CurrentRow.Cells["id"].Value);
            string sqlUpdate = "UPDATE Chamados SET Status = @Status WHERE id = @id";

            try
            {

                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlCommand comando = new SqlCommand(sqlUpdate, conexao))
                {
                    comando.Parameters.AddWithValue("@Status", cmbStatus.Text);
                    comando.Parameters.AddWithValue("@Id", id);

                    if (conexao.State != ConnectionState.Open)
                        conexao.Open();

                    comando.ExecuteNonQuery();
                }

                CarregarChamados();

            }
            catch (Exception ex)
            {

                MessageBox.Show("Erro ao atualizar o status do chamado:\n" + ex.Message, "Erro",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

            private void LimparCapos()
        {
            txtSolicitante.Clear();
            txtDescricao.Clear();
            cmbPrioridade.SelectedIndex = -1;
            cmbSetor.SelectedIndex = -1;
            cmbTipo.SelectedIndex = -1;
        }
        

        
        
    }
}
