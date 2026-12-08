using Microsoft.Data.SqlClient;
using GymControl.Logica;

namespace GymControl.Datos
{
    // Acceso a la tabla Pago
    public class PagoDatos
    {
        // Consulta: pagos con el nombre del miembro y del plan
        public List<Pago> ObtenerTodos()
        {
            List<Pago> lista = new List<Pago>();

            string sql =
                "SELECT p.IdPago, p.IdMembresia, p.FechaPago, p.Monto, p.MetodoPago, " +
                "m.Nombre + ' ' + m.Apellidos AS NombreMiembro, t.Nombre AS NombreTipo " +
                "FROM Pago p " +
                "INNER JOIN Membresia ms ON ms.IdMembresia = p.IdMembresia " +
                "INNER JOIN Miembro m ON m.IdMiembro = ms.IdMiembro " +
                "INNER JOIN TipoMembresia t ON t.IdTipoMembresia = ms.IdTipoMembresia " +
                "ORDER BY p.FechaPago DESC";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        lista.Add(ConvertirAPago(lector));
                    }
                }
            }
            return lista;
        }

        // Inserción: devuelve el Id asignado por la base de datos
        public int Insertar(Pago pago)
        {
            string sql = "INSERT INTO Pago (IdMembresia, FechaPago, Monto, MetodoPago) " +
                         "OUTPUT INSERTED.IdPago " +
                         "VALUES (@membresia, @fecha, @monto, @metodo)";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                AgregarParametros(comando, pago);
                conexion.Open();
                return (int)comando.ExecuteScalar();
            }
        }

        // Modificación: devuelve cuántas filas se actualizaron
        public int Actualizar(Pago pago)
        {
            string sql = "UPDATE Pago SET IdMembresia = @membresia, FechaPago = @fecha, " +
                         "Monto = @monto, MetodoPago = @metodo WHERE IdPago = @id";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                AgregarParametros(comando, pago);
                comando.Parameters.AddWithValue("@id", pago.IdPago);
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        // Eliminación
        public int Eliminar(int idPago)
        {
            string sql = "DELETE FROM Pago WHERE IdPago = @id";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@id", idPago);
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        // ---------- Métodos auxiliares ----------

        private void AgregarParametros(SqlCommand comando, Pago pago)
        {
            comando.Parameters.AddWithValue("@membresia", pago.IdMembresia);
            comando.Parameters.AddWithValue("@fecha", pago.FechaPago);
            comando.Parameters.AddWithValue("@monto", pago.Monto);
            comando.Parameters.AddWithValue("@metodo", pago.MetodoPago);
        }

        private Pago ConvertirAPago(SqlDataReader lector)
        {
            Pago pago = new Pago();
            pago.IdPago = lector.GetInt32(lector.GetOrdinal("IdPago"));
            pago.IdMembresia = lector.GetInt32(lector.GetOrdinal("IdMembresia"));
            pago.FechaPago = lector.GetDateTime(lector.GetOrdinal("FechaPago"));
            pago.Monto = lector.GetDecimal(lector.GetOrdinal("Monto"));
            pago.MetodoPago = lector.GetString(lector.GetOrdinal("MetodoPago"));
            pago.NombreMiembro = lector.GetString(lector.GetOrdinal("NombreMiembro"));
            pago.NombreTipo = lector.GetString(lector.GetOrdinal("NombreTipo"));
            return pago;
        }
    }
}