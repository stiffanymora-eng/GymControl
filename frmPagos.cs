using GymControl.Logica;

namespace GymControl
{
    public partial class frmPagos : Form
    {
        private readonly PagoLogica logica = new PagoLogica();
        private List<Membresia> membresias = new List<Membresia>();
        private List<Pago> pagos = new List<Pago>();
        private List<Pago> pagosMostrados = new List<Pago>();
        private int idSeleccionado = 0;                    // 0 significa "pago nuevo"
        private DateTime fechaPagoActual = DateTime.Now;   // se conserva al modificar un pago
        private bool cargando = false;                     // evita reaccionar mientras se llenan los controles

        public frmPagos()
        {
            InitializeComponent();

            // Al cambiar la membresía seleccionada, se actualiza el saldo pendiente
            cboMembresia.SelectedIndexChanged += (sender, e) =>
            {
                if (!cargando)
                {
                    ActualizarSaldo();
                }
            };
        }

        private void frmPagos_Load(object sender, EventArgs e)
        {
            cboMetodo.Items.AddRange(new object[] { "Efectivo", "Tarjeta", "SINPE" });
            CargarMembresias();
            CargarPagos();
            LimpiarFormulario();
        }

        // ---------- Eventos: solo llaman a métodos con responsabilidades claras ----------

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarPago();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarPago();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltro();
        }

        private void dgvPagos_SelectionChanged(object sender, EventArgs e)
        {
            if (cargando || dgvPagos.CurrentRow == null || !dgvPagos.CurrentRow.Selected)
            {
                return;
            }

            int id = Convert.ToInt32(dgvPagos.CurrentRow.Cells["IdPago"].Value);
            Pago? seleccionado = pagosMostrados.Find(p => p.IdPago == id);
            if (seleccionado != null)
            {
                MostrarPago(seleccionado);
            }
        }

        // ---------- Operaciones ----------

        private void CargarMembresias()
        {
            cargando = true;
            try
            {
                membresias = logica.ObtenerMembresias();

                cboMembresia.DisplayMember = "Texto";
                cboMembresia.ValueMember = "IdMembresia";
                cboMembresia.DataSource = membresias.Select(m => new
                {
                    m.IdMembresia,
                    Texto = m.NombreMiembro + " - " + m.NombreTipo + " (vence " + m.FechaVencimiento.ToString("dd/MM/yyyy") + ")"
                }).ToList();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar las membresías.\n\n" + ex.Message);
            }
            cargando = false;
        }

        private void CargarPagos()
        {
            try
            {
                pagos = logica.ObtenerTodos();
                AplicarFiltro();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo consultar la información de los pagos.\n\n" + ex.Message);
            }
        }

        // Filtra la tabla por el nombre del miembro
        private void AplicarFiltro()
        {
            string texto = txtBuscar.Text.Trim().ToLower();
            pagosMostrados = pagos.Where(p => texto == "" || p.NombreMiembro.ToLower().Contains(texto)).ToList();
            MostrarEnTabla();
        }

        private void GuardarPago()
        {
            Pago pago = LeerFormulario();
            bool esNuevo = pago.IdPago == 0;

            try
            {
                Dictionary<string, string> errores = logica.Guardar(pago, txtMonto.Text);

                if (errores.Count > 0)
                {
                    MostrarErrores(errores);
                    MessageBox.Show("Revise los campos marcados con error.", "Datos no válidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(esNuevo ? "Pago registrado correctamente." : "Pago actualizado correctamente.",
                    "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarMembresias();   // el saldo pendiente cambió
                CargarPagos();
                LimpiarFormulario();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar el pago.\n\n" + ex.Message);
            }
        }

        private void EliminarPago()
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un pago de la tabla para eliminarlo.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar el pago de ₡" + txtMonto.Text + "?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                logica.Eliminar(idSeleccionado);
                MessageBox.Show("Pago eliminado correctamente.", "Operación exitosa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarMembresias();
                CargarPagos();
                LimpiarFormulario();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar el pago.\n\n" + ex.Message);
            }
        }

        // ---------- Apoyo de la interfaz ----------

        private void MostrarEnTabla()
        {
            cargando = true;

            dgvPagos.DataSource = pagosMostrados.Select(p => new
            {
                p.IdPago,
                Miembro = p.NombreMiembro,
                Plan = p.NombreTipo,
                Fecha = p.FechaPago.ToString("dd/MM/yyyy HH:mm"),
                Monto = "₡" + p.Monto.ToString("N0"),
                Metodo = p.MetodoPago
            }).ToList();

            dgvPagos.Columns["IdPago"].Visible = false;
            dgvPagos.Columns["Metodo"].HeaderText = "Método";
            dgvPagos.ClearSelection();

            cargando = false;
        }

        private Pago LeerFormulario()
        {
            Pago pago = new Pago();
            pago.IdPago = idSeleccionado;
            pago.IdMembresia = cboMembresia.SelectedValue is int idMembresia ? idMembresia : 0;
            pago.MetodoPago = cboMetodo.SelectedItem?.ToString() ?? "";
            pago.FechaPago = fechaPagoActual;
            return pago;
        }

        private void MostrarPago(Pago pago)
        {
            cargando = true;
            idSeleccionado = pago.IdPago;
            fechaPagoActual = pago.FechaPago;
            cboMembresia.SelectedValue = pago.IdMembresia;
            txtMonto.Text = pago.Monto.ToString("0.##");
            cboMetodo.SelectedItem = pago.MetodoPago;
            cargando = false;

            ActualizarSaldo();
            errorProvider.Clear();
            btnGuardar.Text = "Actualizar";
            btnEliminar.Enabled = true;
        }

        private void LimpiarFormulario()
        {
            cargando = true;
            idSeleccionado = 0;
            fechaPagoActual = DateTime.Now;
            cboMembresia.SelectedIndex = -1;
            txtMonto.Clear();
            cboMetodo.SelectedIndex = 0;
            cargando = false;

            ActualizarSaldo();
            errorProvider.Clear();
            btnGuardar.Text = "Guardar";
            btnEliminar.Enabled = false;
            dgvPagos.ClearSelection();
            cboMembresia.Focus();
        }

        // Muestra el saldo pendiente calculado de la membresía seleccionada
        private void ActualizarSaldo()
        {
            Membresia? membresia = ObtenerMembresiaSeleccionada();
            lblSaldo.Text = membresia == null ? "-" : "₡" + membresia.SaldoPendiente.ToString("N0");
        }

        private Membresia? ObtenerMembresiaSeleccionada()
        {
            return cboMembresia.SelectedValue is int idMembresia
                ? membresias.Find(m => m.IdMembresia == idMembresia)
                : null;
        }

        // Marca con ErrorProvider cada campo que tiene un error
        private void MostrarErrores(Dictionary<string, string> errores)
        {
            errorProvider.Clear();
            foreach (KeyValuePair<string, string> error in errores)
            {
                Control? control = ObtenerControl(error.Key);
                if (control != null)
                {
                    errorProvider.SetError(control, error.Value);
                }
            }
        }

        private Control? ObtenerControl(string campo)
        {
            switch (campo)
            {
                case "Membresia": return cboMembresia;
                case "Monto": return txtMonto;
                case "MetodoPago": return cboMetodo;
                default: return null;
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
