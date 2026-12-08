using Microsoft.Data.SqlClient;
using GymControl.Logica;

namespace GymControl.Datos
{
    // Acceso a la tabla Membresia (y lectura de sus pagos y de los tipos)
    public class MembresiaDatos
    {
        // Consulta: membresías con el nombre del miembro y del plan, más sus pagos
        public List<Membresia> ObtenerTodas()
        {
            List<Membresia> lista = new List<Membresia>();
            Dictionary<int, Membresia> porId = new Dictionary<int, Membresia>();

            string sqlMembresias =
                "SELECT ms.IdMembresia, ms.IdMiembro, ms.IdTipoMembresia, ms.IdEntrenador, " +
                "ms.FechaInicio, ms.FechaVencimiento, ms.PrecioAcordado, " +
                "m.Nombre + ' ' + m.Apellidos AS NombreMiembro, t.Nombre AS NombreTipo " +
                "FROM Membresia ms " +
                "INNER JOIN Miembro m ON m.IdMiembro = ms.IdMiembro " +
                "INNER JOIN TipoMembresia t ON t.IdTipoMembresia = ms.IdTipoMembresia " +
                "ORDER BY ms.FechaVencimiento DESC";

            string sqlPagos = "SELECT IdPago, IdMembresia, FechaPago, Monto, MetodoPago FROM Pago";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            {
                conexion.Open();

                using (SqlCommand comando = new SqlCommand(sqlMembresias, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Membresia membresia = ConvertirAMembresia(lector);
                        lista.Add(membresia);
                        porId[membresia.IdMembresia] = membresia;
                    }
                }

                // Los pagos se agregan a la lista Pagos de cada membresía
                using (SqlCommand comando = new SqlCommand(sqlPagos, conexion))
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        Pago pago = new Pago();
                        pago.IdPago = lector.GetInt32(lector.GetOrdinal("IdPago"));
                        pago.IdMembresia = lector.GetInt32(lector.GetOrdinal("IdMembresia"));
                        pago.FechaPago = lector.GetDateTime(lector.GetOrdinal("FechaPago"));
                        pago.Monto = lector.GetDecimal(lector.GetOrdinal("Monto"));
                        pago.MetodoPago = lector.GetString(lector.GetOrdinal("MetodoPago"));

                        if (porId.TryGetValue(pago.IdMembresia, out Membresia? membresiaDelPago))
                        {
                            membresiaDelPago.Pagos.Add(pago);
                        }
                    }
                }
            }
            return lista;
        }

        public List<TipoMembresia> ObtenerTipos()
        {
            List<TipoMembresia> lista = new List<TipoMembresia>();
            string sql = "SELECT IdTipoMembresia, Nombre, DuracionDias, Precio FROM TipoMembresia ORDER BY DuracionDias";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                conexion.Open();
                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    while (lector.Read())
                    {
                        TipoMembresia tipo = new TipoMembresia();
                        tipo.IdTipoMembresia = lector.GetInt32(lector.GetOrdinal("IdTipoMembresia"));
                        tipo.Nombre = lector.GetString(lector.GetOrdinal("Nombre"));
                        tipo.DuracionDias = lector.GetInt32(lector.GetOrdinal("DuracionDias"));
                        tipo.Precio = lector.GetDecimal(lector.GetOrdinal("Precio"));
                        lista.Add(tipo);
                    }
                }
            }
            return lista;
        }

        // Inserción: devuelve el Id asignado por la base de datos
        public int Insertar(Membresia membresia)
        {
            string sql = "INSERT INTO Membresia (IdMiembro, IdTipoMembresia, IdEntrenador, FechaInicio, FechaVencimiento, PrecioAcordado) " +
                         "OUTPUT INSERTED.IdMembresia " +
                         "VALUES (@miembro, @tipo, @entrenador, @inicio, @vencimiento, @precio)";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                AgregarParametros(comando, membresia);
                conexion.Open();
                return (int)comando.ExecuteScalar();
            }
        }

        // Modificación: devuelve cuántas filas se actualizaron
        public int Actualizar(Membresia membresia)
        {
            string sql = "UPDATE Membresia SET IdMiembro = @miembro, IdTipoMembresia = @tipo, IdEntrenador = @entrenador, " +
                         "FechaInicio = @inicio, FechaVencimiento = @vencimiento, PrecioAcordado = @precio " +
                         "WHERE IdMembresia = @id";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                AgregarParametros(comando, membresia);
                comando.Parameters.AddWithValue("@id", membresia.IdMembresia);
                conexion.Open();
                return comando.ExecuteNonQuery();
            }
        }

        // Eliminación: la base de datos impide borrar una membresía que tiene pagos
        public int Eliminar(int idMembresia)
        {
            string sql = "DELETE FROM Membresia WHERE IdMembresia = @id";

            try
            {
                using (SqlConnection conexion = ConexionBD.ObtenerConexion())
                using (SqlCommand comando = new SqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@id", idMembresia);
                    conexion.Open();
                    return comando.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 547)   // 547 = violación de llave foránea
            {
                throw new InvalidOperationException("No se puede eliminar la membresía porque tiene pagos registrados.");
            }
        }

        // Duplicados: ¿el miembro ya tiene otra membresía que se traslapa con estas fechas?
        public bool ExisteTraslape(int idMiembro, DateTime inicio, DateTime vencimiento, int idExcluir)
        {
            string sql = "SELECT COUNT(*) FROM Membresia " +
                         "WHERE IdMiembro = @miembro AND IdMembresia <> @id " +
                         "AND FechaInicio <= @vencimiento AND FechaVencimiento >= @inicio";

            using (SqlConnection conexion = ConexionBD.ObtenerConexion())
            using (SqlCommand comando = new SqlCommand(sql, conexion))
            {
                comando.Parameters.AddWithValue("@miembro", idMiembro);
                comando.Parameters.AddWithValue("@id", idExcluir);
                comando.Parameters.AddWithValue("@inicio", inicio);
                comando.Parameters.AddWithValue("@vencimiento", vencimiento);
                conexion.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
        }

        // ---------- Métodos auxiliares ----------

        private void AgregarParametros(SqlCommand comando, Membresia membresia)
        {
            comando.Parameters.AddWithValue("@miembro", membresia.IdMiembro);
            comando.Parameters.AddWithValue("@tipo", membresia.IdTipoMembresia);
            comando.Parameters.AddWithValue("@entrenador", (object?)membresia.IdEntrenador ?? DBNull.Value);
            comando.Parameters.AddWithValue("@inicio", membresia.FechaInicio);
            comando.Parameters.AddWithValue("@vencimiento", membresia.FechaVencimiento);
            comando.Parameters.AddWithValue("@precio", membresia.PrecioAcordado);
        }

        private Membresia ConvertirAMembresia(SqlDataReader lector)
        {
            Membresia membresia = new Membresia();
            membresia.IdMembresia = lector.GetInt32(lector.GetOrdinal("IdMembresia"));
            membresia.IdMiembro = lector.GetInt32(lector.GetOrdinal("IdMiembro"));
            membresia.IdTipoMembresia = lector.GetInt32(lector.GetOrdinal("IdTipoMembresia"));

            int posicionEntrenador = lector.GetOrdinal("IdEntrenador");
            if (!lector.IsDBNull(posicionEntrenador))
            {
                membresia.IdEntrenador = lector.GetInt32(posicionEntrenador);
            }

            membresia.FechaInicio = lector.GetDateTime(lector.GetOrdinal("FechaInicio"));
            membresia.FechaVencimiento = lector.GetDateTime(lector.GetOrdinal("FechaVencimiento"));
            membresia.PrecioAcordado = lector.GetDecimal(lector.GetOrdinal("PrecioAcordado"));
            membresia.NombreMiembro = lector.GetString(lector.GetOrdinal("NombreMiembro"));
            membresia.NombreTipo = lector.GetString(lector.GetOrdinal("NombreTipo"));
            return membresia;
        }
    }
}