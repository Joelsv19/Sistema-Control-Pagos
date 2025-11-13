using System.Data.SqlClient;

namespace SistemaControlPagos.Clases
{
    public class Conexion
    {
        public SqlConnection Conectar()
        {
            SqlConnection conexion = new SqlConnection("Server=MSI\\SQLEXPRESS; Database=ControlPagos; Integrated Security=True; ");
            conexion.Open();
            return conexion;
        }
    }
}
