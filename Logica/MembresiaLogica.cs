using GymControl.Datos;

namespace GymControl.Logica
{
    // Reglas de negocio y validaciones de las membresías
    public class MembresiaLogica
    {
        private readonly MembresiaDatos datos = new MembresiaDatos();
        private readonly MiembroDatos miembroDatos = new MiembroDatos();

        public List<Membresia> ObtenerTodas()
        {
            return datos.ObtenerTodas();
        }

        public List<TipoMembresia> ObtenerTipos()
        {
            return datos.ObtenerTipos();
        }

        // Solo los miembros activos pueden recibir una membresía nueva
        public List<Miembro> ObtenerMiembrosActivos()
        {
            return miembroDatos.ObtenerTodos().Where(m => m.Activo).ToList();
        }

        // Cálculo: fecha de vencimiento = inicio + duración del plan
        public DateTime CalcularVencimiento(DateTime inicio, TipoMembresia tipo)
        {
            return inicio.Date.AddDays(tipo.DuracionDias);
        }

        // Devuelve los errores: clave = campo, valor = mensaje. Vacío significa datos válidos.
        public Dictionary<string, string> Validar(Membresia membresia, string textoPrecio, out decimal precio)
        {
            Dictionary<string, string> errores = new Dictionary<string, string>();
            TipoMembresia? tipo = ObtenerTipos().Find(t => t.IdTipoMembresia == membresia.IdTipoMembresia);

            if (membresia.IdMiembro == 0)
            {
                errores["Miembro"] = "Seleccione un miembro.";
            }

            if (tipo == null)
            {
                errores["Tipo"] = "Seleccione un tipo de membresía.";
            }

            // Precio: número, mayor que cero, dentro de un máximo razonable
            // y (al modificar) no menor que lo que ya se pagó
            if (!decimal.TryParse(textoPrecio.Trim(), out precio))
            {
                errores["Precio"] = "El precio debe ser un número.";
            }
            else if (precio <= 0)
            {
                errores["Precio"] = "El precio debe ser mayor que 0.";
            }
            else if (precio > 10000000)
            {
                errores["Precio"] = "El precio es demasiado alto (máximo 10 000 000).";
            }
            else if (membresia.IdMembresia != 0)
            {
                Membresia? actual = datos.ObtenerTodas().Find(m => m.IdMembresia == membresia.IdMembresia);
                if (actual != null && precio < actual.TotalPagado)
                {
                    errores["Precio"] = "El precio no puede ser menor que lo ya pagado (₡" +
                                        actual.TotalPagado.ToString("N0") + ").";
                }
            }

            // Fecha de inicio: dentro de un año antes o después de hoy
            DateTime inicio = membresia.FechaInicio.Date;
            if (inicio < DateTime.Today.AddYears(-1) || inicio > DateTime.Today.AddYears(1))
            {
                errores["FechaInicio"] = "La fecha de inicio debe estar dentro de un año de la fecha actual.";
            }

            // Duplicado: el miembro no puede tener dos membresías vigentes en las mismas fechas
            if (!errores.ContainsKey("Miembro") && !errores.ContainsKey("FechaInicio") && tipo != null)
            {
                membresia.FechaVencimiento = CalcularVencimiento(inicio, tipo);

                if (datos.ExisteTraslape(membresia.IdMiembro, inicio, membresia.FechaVencimiento, membresia.IdMembresia))
                {
                    errores["FechaInicio"] = "El miembro ya tiene una membresía vigente en esas fechas.";
                }
            }

            return errores;
        }

        // Valida y guarda. Si no hay errores, la membresía quedó guardada.
        public Dictionary<string, string> Guardar(Membresia membresia, string textoPrecio)
        {
            Dictionary<string, string> errores = Validar(membresia, textoPrecio, out decimal precio);
            if (errores.Count > 0)
            {
                return errores;
            }

            membresia.PrecioAcordado = precio;

            if (membresia.IdMembresia == 0)
            {
                membresia.IdMembresia = datos.Insertar(membresia);
            }
            else if (datos.Actualizar(membresia) == 0)
            {
                throw new InvalidOperationException("La membresía ya no existe en la base de datos.");
            }

            return errores;
        }

        public void Eliminar(int idMembresia)
        {
            if (datos.Eliminar(idMembresia) == 0)
            {
                throw new InvalidOperationException("La membresía ya no existe en la base de datos.");
            }
        }
    }
}