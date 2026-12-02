using Microsoft.Data.SqlClient;
using System.Runtime.Intrinsics.X86;

namespace Cadastro_Clientes.cs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtSenha.Text))

            {
                MessageBox.Show("Preencha todos os campos.",
                    "Erro",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            string sql = @"
                INSERT INTO Clientes (Email, Senha)
                VALUES ( @Email, @Senha)";

            using (SqlConnection conexao = BancoDados.Conectar())
            using (SqlCommand comando = new SqlCommand(sql, conexao))
            {

                comando.Parameters.AddWithValue("@Email", txtEmail.Text);
                comando.Parameters.AddWithValue("@Senha", txtSenha.Text);

                conexao.Open();
                comando.ExecuteNonQuery();
            }

            MessageBox.Show("Cliente cadastrado com sucesso!");
             

            txtEmail.Clear();
            txtSenha.Clear();


            MessageBox.Show(
           "Cadastro realizado com sucesso!",
            "Sucesso",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information
);

            Login_Clientes login = new Login_Clientes();
            login.Show();

            this.Hide();
        }

        private void btnEntrarLogin_Click(object sender, EventArgs e)
        {


            Login_Clientes login = new Login_Clientes();
            login.Show();

            this.Hide();
        }
    }
}


