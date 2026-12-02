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
    public partial class Login_Clientes : Form
    {
        public Login_Clientes()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogEmail.Text) ||
                string.IsNullOrWhiteSpace(txtLoginSenha.Text))
            {
                MessageBox.Show(
                    "Digite seu email e senha.",
                    "Atenção",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string sql = @"
                SELECT COUNT(*)
                FROM Clientes
                WHERE Email = @Email AND Senha = @Senha";

            try
            {
                using (SqlConnection conexao = BancoDados.Conectar())
                using (SqlCommand comando = new SqlCommand(sql, conexao))
                {
                    comando.Parameters.AddWithValue("@Email", txtLogEmail.Text);
                    comando.Parameters.AddWithValue("@Senha", txtLoginSenha.Text);

                    conexao.Open();

                    int resultado = Convert.ToInt32(comando.ExecuteScalar());

                    if (resultado > 0)
                    {
                        MessageBox.Show(
                            "Login realizado com sucesso!",
                            "Bem-vindo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information
                        );

                        // Aqui você abre o próximo formulário
                        frmGerente sistema = new frmGerente();
                        sistema.Show();

                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show(
                            "Email ou senha incorretos.",
                            "Erro de login",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao realizar login:\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Login_Clientes_Load(object sender, EventArgs e)
        {

        }
    }
}
