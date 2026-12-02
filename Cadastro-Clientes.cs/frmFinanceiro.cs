using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Cadastro_Clientes.cs
{
    public partial class frmFinanceiro : Form
    {
        public frmFinanceiro()
        {
            InitializeComponent();
        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            try
            {

                // VERIFICAR SE OS CAMPOS ESTÃO PREENCHIDOS
                if (string.IsNullOrWhiteSpace(txtDia.Text) ||
                    string.IsNullOrWhiteSpace(txtMes.Text) ||
                    string.IsNullOrWhiteSpace(txtAno.Text) ||
                    string.IsNullOrWhiteSpace(txtValor.Text))
                {
                    MessageBox.Show(
                        "Preencha todos os campos.",
                        "Atenção",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // CONVERTER OS DIAS, MÊS E ANO PARA INTEIROS
                int dia = int.Parse(txtDia.Text);
                int mes = int.Parse(txtMes.Text);
                int ano = int.Parse(txtAno.Text);

                //CRIAR UMA DATA COM OS VALORES INFORMADOS
                DateTime data = new DateTime(ano, mes, dia);



                // converte os valores 
                decimal valor = decimal.Parse(
                    txtValor.Text,
                    CultureInfo.CurrentCulture);


                // ADICIONAR NO DATAGRIDVIEW
                dgvFaturamento.Rows.Add
               (data.ToString("dd/MM/yyyy"), valor.ToString("c2"));


                // LIMPAR OS CAMPOS DE TEXTO
                txtDia.Clear();
                txtMes.Clear();
                txtAno.Clear();
                txtValor.Clear();

                txtDia.Focus();
                


            }
            catch (Exception)
            {

                MessageBox.Show(
                     "Ocorreu um erro ao calcular o faturamento.",
                     "Erro",
                     MessageBoxButtons.OK,
                     MessageBoxIcon.Error
                 );
            }
        }

        private void frmFinanceiro_Load(object sender, EventArgs e)
        {

        }

        private void dgvFaturamento_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
