using System;
using System.Data;
using System.Runtime.Versioning;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Cadastro_Clientes.cs
{
    public partial class frmGerente : Form
    {
        public frmGerente()
        {
            InitializeComponent();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
        }

        private void frmGerente_Load(object sender, EventArgs e)
        {
        }

        private void btnCdsFnr_Click(object sender, EventArgs e)
        {
            try
            {
                // Verifica se todos os campos estão vazios
                if (string.IsNullOrWhiteSpace(txtFinanceiroEmail.Text) &&
                    string.IsNullOrWhiteSpace(txtFinanceiroSenha.Text) &&
                    string.IsNullOrWhiteSpace(txtRhEmail.Text) &&
                    string.IsNullOrWhiteSpace(txtRhSenha.Text) &&
                    string.IsNullOrWhiteSpace(txtTiEmail.Text) &&
                    string.IsNullOrWhiteSpace(TxtTiSenha.Text))
                {
                    MessageBox.Show(
                        "Preencha pelo menos um funcionário.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );

                    return;
                }

                // Financeiro
                CadastrarFuncionario(
                    "Financeiro",
                    txtFinanceiroEmail.Text,
                    txtFinanceiroSenha.Text
                );

                // RH
                CadastrarFuncionario(
                    "RH",
                    txtRhEmail.Text,
                    txtRhSenha.Text
                );

                // TI
                CadastrarFuncionario(
                    "TI",
                    txtTiEmail.Text,
                    TxtTiSenha.Text
                );

                MessageBox.Show(
                    "Funcionário(s) cadastrado(s) com sucesso!",
                    "Sucesso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Limpar campos
                txtFinanceiroEmail.Clear();
                txtFinanceiroSenha.Clear();

                txtRhEmail.Clear();
                txtRhSenha.Clear();

                txtTiEmail.Clear();
                TxtTiSenha.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Erro ao cadastrar funcionário:\n\n" + ex.Message,
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void CadastrarFuncionario(string setor, string email, string senha)
        {
            // Se os dois campos estiverem vazios,
            // não cadastra esse setor.
            if (string.IsNullOrWhiteSpace(email) &&
                string.IsNullOrWhiteSpace(senha))
            {
                return;
            }

            // Se apenas um dos dois estiver preenchido,
            // informa o erro.
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(senha))
            {
                throw new Exception(
                    $"Preencha o e-mail e a senha do setor {setor}."
                );
            }

            string sql = @"
                INSERT INTO Funcionarios (Setor, Email, Senha)
                VALUES (@Setor, @Email, @Senha)";

            using (SqlConnection conexao = BancoDados.Conectar())
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {
                comando.Parameters.Add("@Setor", SqlDbType.NVarChar, 50).Value = setor;
                comando.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email;
                comando.Parameters.Add("@Senha", SqlDbType.NVarChar, 255).Value = senha;

                conexao.Open();
                comando.ExecuteNonQuery();
            }
        }


        private void btnFinanceiro_Click(object sender, EventArgs e)
        {
            frmLogin_setor loginFinanceiro = new frmLogin_setor("Financeiro");
            loginFinanceiro.Show();
            this.Hide();

        }

        private void btnRh_Click(object sender, EventArgs e)
        {
            frmLogin_setor loginRh = new frmLogin_setor("RH");
            loginRh.Show();
            this.Hide();
        }

        private void btnTi_Click(object sender, EventArgs e)
        {
            frmLogin_setor loginTi = new frmLogin_setor("TI");
            loginTi.Show();
            this.Hide();
        }
    }

}