using System.Data;
using System.Data.SqlClient;

namespace SistemaControlPagos.Clases
{
    public class Cliente
    {
        Conexion con = new Conexion();

        public void Insertar(string nombre, string email)
        {
            SqlConnection conexion = con.Conectar();
            string query = "INSERT INTO Clientes (Nombre, Email) VALUES (@Nombre, @Email)";
            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@Nombre", nombre);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public DataTable Ver()
        {
            SqlConnection conexion = con.Conectar();
            string query = "SELECT * FROM Clientes";
            SqlDataAdapter da = new SqlDataAdapter(query, conexion);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conexion.Close();
            return dt;
        }

        public void Eliminar(int clienteID)
        {
            SqlConnection conexion = con.Conectar();
            SqlCommand cmd1 = new SqlCommand("DELETE FROM Pagos WHERE FacturaID IN (SELECT FacturaID FROM Facturas WHERE ClienteID=@ClienteID)", conexion);
            cmd1.Parameters.AddWithValue("@ClienteID", clienteID);
            cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand("DELETE FROM Facturas WHERE ClienteID=@ClienteID", conexion);
            cmd2.Parameters.AddWithValue("@ClienteID", clienteID);
            cmd2.ExecuteNonQuery();

            SqlCommand cmd3 = new SqlCommand("DELETE FROM Clientes WHERE ClienteID=@ClienteID", conexion);
            cmd3.Parameters.AddWithValue("@ClienteID", clienteID);
            cmd3.ExecuteNonQuery();

            conexion.Close();
        }
    }
}
