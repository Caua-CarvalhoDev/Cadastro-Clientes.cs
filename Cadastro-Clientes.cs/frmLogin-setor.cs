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
    public partial class frmLogin_setor : Form
    {
        private string setor;

        public frmLogin_setor(string setor)
        {
            InitializeComponent();
            this.setor = setor;
            lblSetor.Text = $"Login - {setor}";



        }

        private void frmLogin_setor_Load(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtEmailSetor.Text) ||
                string.IsNullOrWhiteSpace(txtSenhaSetor.Text))
            {
                MessageBox.Show(
                    "Digite o e-mail e a senha.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string sql = @"
                SELECT COUNT(*)
                FROM Funcionarios 
                WHERE Setor = @Setor
                AND Email = @Email
                AND Senha = @Senha";

            try
            {
                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.Add("@Setor", SqlDbType.NVarChar, 50).Value = setor;
                    comando.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = txtEmailSetor.Text;
                    comando.Parameters.Add("@Senha", SqlDbType.NVarChar, 255).Value = txtSenhaSetor.Text;

                    conexao.Open();

                    int resultado = Convert.ToInt32(comando.ExecuteScalar());

                    if (resultado > 0)
                    {
                        AbrirFormularioDoSetor();
                    }
                    else
                    {
                        MessageBox.Show(
                            "E-mail ou senha incorretos.",
                            "Login inválido",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao realizar login:\n\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void AbrirFormularioDoSetor()
        {
            Form formulario;

            if (setor == "Financeiro")
            {
                formulario = new frmFinanceiro();
            }
            else if (setor == "RH")
            {
                formulario = new frmRh();
            }
            else if (setor == "TI")
            {
                formulario = new frmTi();
            }
            else
            {
                MessageBox.Show(
                    "Setor inválido.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            formulario.Show();
            this.Hide();
        }

    }
    
}
