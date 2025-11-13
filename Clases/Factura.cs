using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaControlPagos.Clases
{
    public class Factura
    {
        Conexion con = new Conexion();

        public void Insertar(int clienteID, DateTime fecha, decimal monto)
        {
            SqlConnection conexion = con.Conectar();
            string query = "INSERT INTO Facturas (ClienteID, FechaFactura, Monto) VALUES (@ClienteID, @FechaFactura, @Monto)";
            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@ClienteID", clienteID);
            cmd.Parameters.AddWithValue("@FechaFactura", fecha);
            cmd.Parameters.AddWithValue("@Monto", monto);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public DataTable VerPorCliente(int clienteID)
        {
            SqlConnection conexion = con.Conectar();
            string query = "SELECT * FROM Facturas WHERE ClienteID=@ClienteID";
            SqlDataAdapter da = new SqlDataAdapter(query, conexion);
            da.SelectCommand.Parameters.AddWithValue("@ClienteID", clienteID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conexion.Close();
            return dt;
        }

        public void Eliminar(int facturaID)
        {
            SqlConnection conexion = con.Conectar();
            SqlCommand cmd1 = new SqlCommand("DELETE FROM Pagos WHERE FacturaID=@FacturaID", conexion);
            cmd1.Parameters.AddWithValue("@FacturaID", facturaID);
            cmd1.ExecuteNonQuery();

            SqlCommand cmd2 = new SqlCommand("DELETE FROM Facturas WHERE FacturaID=@FacturaID", conexion);
            cmd2.Parameters.AddWithValue("@FacturaID", facturaID);
            cmd2.ExecuteNonQuery();

            conexion.Close();
        }
    }
}
