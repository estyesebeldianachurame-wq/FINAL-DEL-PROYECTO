using System.Data.SqlClient;

namespace SIRAT
{
    public class ConexionBD
    {
        private static string cadena =
            @"Server=.\SQLEXPRESS;Database=SIRAT_BD_;
              Integrated Security=True;TrustServerCertificate=True;";

        public static SqlConnection Conectar()
        {
            return new SqlConnection(cadena);
        }
    }
}





    
