using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Cadastro_Clientes.cs
{
    public partial class frmRh : Form
    {
        public frmRh()
        {
            InitializeComponent();
        }

        private void frmRh_Load(object sender, EventArgs e)
        {
            CarregarGrid();
            dgvRh.ReadOnly = true;
            dgvRh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRh.AllowUserToAddRows = false;
            dgvRh.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNome.Text) ||
               string.IsNullOrWhiteSpace(txtCpf.Text) ||
               string.IsNullOrWhiteSpace(txtSalario.Text) ||
               string.IsNullOrWhiteSpace(cmbCargo.Text))
            {
                MessageBox.Show(
                    "Preencha todos os campos.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!decimal.TryParse(txtSalario.Text, out decimal salario))

            {
                MessageBox.Show(
                    "Salário inválido. Digite um valor numérico.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            string sql = @"
               INSERT INTO Rh (Nome, Cpf, Salario, Cargo)
                VALUES (@Nome, @Cpf, @Salario, @Cargo)";

            try
            {
                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Nome", txtNome.Text);
                    comando.Parameters.AddWithValue("@Cpf", txtCpf.Text);
                    comando.Parameters.AddWithValue("@Salario", salario);
                    comando.Parameters.AddWithValue("@Cargo", cmbCargo.Text);

                    if (conexao.State != ConnectionState.Open)
                    {
                        conexao.Open();
                    }
                    comando.ExecuteNonQuery();
                }
                MessageBox.Show("Funcionario cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (SqlException ex)
            {


                MessageBox.Show("Erro ao cadastrar funcionário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao cadastrar funcionário: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }





            CarregarGrid();

        }

        private void CarregarGrid()
        {
            string sql = "SELECT Id, Nome, Cpf, Salario, Cargo FROM Rh";

            try
            {
                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conexao))
                {
                    DataTable tabela = new DataTable();
                    adaptador.Fill(tabela);
                    dgvRh.DataSource = tabela;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar dados: " + ex.Message, "Erro", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

       

        private void cmbCargo_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }
    }
}
