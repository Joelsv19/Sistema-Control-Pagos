using System;
using System.Data;
using System.Data.SqlClient;

namespace SistemaControlPagos.Clases
{
    public class Pago
    {
        Conexion con = new Conexion();

        public void Insertar(int facturaID, DateTime fecha, decimal monto)
        {
            SqlConnection conexion = con.Conectar();
            string query = "INSERT INTO Pagos (FacturaID, FechaPago, Monto) VALUES (@FacturaID, @FechaPago, @Monto)";
            SqlCommand cmd = new SqlCommand(query, conexion);
            cmd.Parameters.AddWithValue("@FacturaID", facturaID);
            cmd.Parameters.AddWithValue("@FechaPago", fecha);
            cmd.Parameters.AddWithValue("@Monto", monto);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }

        public DataTable VerPorFactura(int facturaID)
        {
            SqlConnection conexion = con.Conectar();
            string query = "SELECT * FROM Pagos WHERE FacturaID=@FacturaID";
            SqlDataAdapter da = new SqlDataAdapter(query, conexion);
            da.SelectCommand.Parameters.AddWithValue("@FacturaID", facturaID);
            DataTable dt = new DataTable();
            da.Fill(dt);
            conexion.Close();
            return dt;
        }

        public void Eliminar(int pagoID)
        {
            SqlConnection conexion = con.Conectar();
            SqlCommand cmd = new SqlCommand("DELETE FROM Pagos WHERE PagoID=@PagoID", conexion);
            cmd.Parameters.AddWithValue("@PagoID", pagoID);
            cmd.ExecuteNonQuery();
            conexion.Close();
        }
    }
}
