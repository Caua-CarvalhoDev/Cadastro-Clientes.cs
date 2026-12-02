using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Cadastro_Clientes
{
    public static class BancoDados
    {
        private static string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Cadastro;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection Conectar()
        {
            return new SqlConnection(connectionString);
        }
    }
}