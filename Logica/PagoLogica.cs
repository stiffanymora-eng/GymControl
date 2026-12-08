using GymControl.Datos;

namespace GymControl.Logica
{
    // Reglas de negocio y validaciones de los pagos
    public class PagoLogica
    {
        private readonly PagoDatos datos = new PagoDatos();
        private readonly MembresiaDatos membresiaDatos = new MembresiaDatos();
        private static readonly string[] metodosPermitidos = { "Efectivo", "Tarjeta", "SINPE" };

        public List<Pago> ObtenerTodos()
        {
            return datos.ObtenerTodos();
        }

        // Las membresías traen sus pagos, así que de ahí sale el saldo pendiente
        public List<Membresia> ObtenerMembresias()
        {
            return membresiaDatos.ObtenerTodas();
        }

        // Devuelve los errores: clave = campo, valor = mensaje. Vacío significa datos válidos.
        public Dictionary<string, string> Validar(Pago pago, string textoMonto, out decimal monto)
        {
            Dictionary<string, string> errores = new Dictionary<string, string>();
            Membresia? membresia = null;

            if (pago.IdMembresia == 0)
            {
                errores["Membresia"] = "Seleccione una membresía.";
            }
            else
            {
                membresia = membresiaDatos.ObtenerTodas().Find(m => m.IdMembresia == pago.IdMembresia);
                if (membresia == null)
                {
                    errores["Membresia"] = "La membresía seleccionada ya no existe.";
                }
            }

            if (Array.IndexOf(metodosPermitidos, pago.MetodoPago) < 0)
            {
                errores["MetodoPago"] = "Seleccione un método de pago.";
            }

            // Monto: número, mayor que cero y que no supere el saldo pendiente
            if (!decimal.TryParse(textoMonto.Trim(), out monto))
            {
                errores["Monto"] = "El monto debe ser un número.";
            }
            else if (monto <= 0)
            {
                errores["Monto"] = "El monto debe ser mayor que 0.";
            }
            else if (membresia != null)
            {
                decimal saldoDisponible = membresia.SaldoPendiente;

                // Si se está modificando un pago, su monto anterior vuelve a estar disponible
                Pago? original = membresia.Pagos.Find(p => p.IdPago == pago.IdPago);
                if (pago.IdPago != 0 && original != null)
                {
                    saldoDisponible += original.Monto;
                }

                if (saldoDisponible <= 0)
                {
                    errores["Monto"] = "Esta membresía ya está pagada por completo.";
                }
                else if (monto > saldoDisponible)
                {
                    errores["Monto"] = "El monto no puede ser mayor que el saldo pendiente (₡" +
                                       saldoDisponible.ToString("N0") + ").";
                }
            }

            return errores;
        }

        // Valida y guarda. Si no hay errores, el pago quedó guardado.
        public Dictionary<string, string> Guardar(Pago pago, string textoMonto)
        {
            Dictionary<string, string> errores = Validar(pago, textoMonto, out decimal monto);
            if (errores.Count > 0)
            {
                return errores;
            }

            pago.Monto = monto;

            if (pago.IdPago == 0)
            {
                pago.FechaPago = DateTime.Now;   // la fecha y hora del pago las pone el sistema
                pago.IdPago = datos.Insertar(pago);
            }
            else if (datos.Actualizar(pago) == 0)
            {
                throw new InvalidOperationException("El pago ya no existe en la base de datos.");
            }

            return errores;
        }

        public void Eliminar(int idPago)
        {
            if (datos.Eliminar(idPago) == 0)
            {
                throw new InvalidOperationException("El pago ya no existe en la base de datos.");
            }
        }
    }
}