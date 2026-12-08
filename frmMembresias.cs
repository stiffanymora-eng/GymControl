using GymControl.Logica;

namespace GymControl
{
    public partial class frmMembresias : Form
    {
        private readonly MembresiaLogica logica = new MembresiaLogica();
        private List<Membresia> membresias = new List<Membresia>();
        private List<Membresia> membresiasMostradas = new List<Membresia>();
        private List<TipoMembresia> tipos = new List<TipoMembresia>();
        private int idSeleccionado = 0;          // 0 significa "membresía nueva"
        private int? idEntrenadorActual = null;  // se conserva al editar
        private bool cargando = false;           // evita reaccionar mientras se llenan los controles

        public frmMembresias()
        {
            InitializeComponent();
        }

        private void frmMembresias_Load(object sender, EventArgs e)
        {
            cargando = true;
            try
            {
                cboMiembro.DisplayMember = "NombreCompleto";
                cboMiembro.ValueMember = "IdMiembro";
                cboMiembro.DataSource = logica.ObtenerMiembrosActivos();

                tipos = logica.ObtenerTipos();
                cboTipo.DisplayMember = "Nombre";
                cboTipo.ValueMember = "IdTipoMembresia";
                cboTipo.DataSource = tipos;

                cboFiltroEstado.Items.AddRange(new object[] { "Todas", "Activa", "Por vencer", "Vencida" });
                cboFiltroEstado.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MostrarError("No se pudieron cargar los datos iniciales.\n\n" + ex.Message);
            }
            cargando = false;

            CargarMembresias();
            LimpiarFormulario();
        }

        // ---------- Eventos: solo llaman a métodos con responsabilidades claras ----------

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarMembresia();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarMembresia();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void cboFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando)
            {
                return;
            }
            ActualizarVencimiento();
            ProponerPrecio();
        }

        private void dtpFechaInicio_ValueChanged(object sender, EventArgs e)
        {
            if (cargando)
            {
                return;
            }
            ActualizarVencimiento();
        }

        private void dgvMembresias_SelectionChanged(object sender, EventArgs e)
        {
            if (cargando || dgvMembresias.CurrentRow == null || !dgvMembresias.CurrentRow.Selected)
            {
                return;
            }

            int id = (int)dgvMembresias.CurrentRow.Cells["IdMembresia"].Value;
            Membresia? seleccionada = membresiasMostradas.Find(m => m.IdMembresia == id);
            if (seleccionada != null)
            {
                MostrarMembresia(seleccionada);
            }
        }

        // ---------- Operaciones ----------

        private void CargarMembresias()
        {
            try
            {
                membresias = logica.ObtenerTodas();
                AplicarFiltros();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo consultar la información de las membresías.\n\n" + ex.Message);
            }
        }

        // Filtra por nombre del miembro y por estado calculado
        private void AplicarFiltros()
        {
            if (cargando)
            {
                return;
            }

            string texto = txtBuscar.Text.Trim().ToLower();
            string estado = cboFiltroEstado.SelectedItem?.ToString() ?? "Todas";

            membresiasMostradas = membresias.Where(m =>
                (texto == "" || m.NombreMiembro.ToLower().Contains(texto)) &&
                (estado == "Todas" || m.Estado == estado)).ToList();

            MostrarEnTabla();
        }

        private void GuardarMembresia()
        {
            Membresia membresia = LeerFormulario();
            bool esNueva = membresia.IdMembresia == 0;

            try
            {
                Dictionary<string, string> errores = logica.Guardar(membresia, txtPrecio.Text);

                if (errores.Count > 0)
                {
                    MostrarErrores(errores);
                    MessageBox.Show("Revise los campos marcados con error.", "Datos no válidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(esNueva ? "Membresía registrada correctamente." : "Membresía actualizada correctamente.",
                    "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarMembresias();
                LimpiarFormulario();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar la membresía.\n\n" + ex.Message);
            }
        }

        private void EliminarMembresia()
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione una membresía de la tabla para eliminarla.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar la membresía de " + cboMiembro.Text + "?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                logica.Eliminar(idSeleccionado);
                MessageBox.Show("Membresía eliminada correctamente.", "Operación exitosa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarMembresias();
                LimpiarFormulario();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar la membresía.\n\n" + ex.Message);
            }
        }

        // ---------- Apoyo de la interfaz ----------

        private void MostrarEnTabla()
        {
            cargando = true;

            // Los valores calculados vienen de la clase Membresia
            dgvMembresias.DataSource = membresiasMostradas.Select(m => new
            {
                m.IdMembresia,
                Miembro = m.NombreMiembro,
                Plan = m.NombreTipo,
                Inicio = m.FechaInicio.ToString("dd/MM/yyyy"),
                Vence = m.FechaVencimiento.ToString("dd/MM/yyyy"),
                DiasRestantes = m.DiasRestantes,
                Estado = m.Estado,
                Pagado = "₡" + m.TotalPagado.ToString("N0"),
                Saldo = "₡" + m.SaldoPendiente.ToString("N0")
            }).ToList();

            dgvMembresias.Columns["IdMembresia"].Visible = false;
            dgvMembresias.Columns["DiasRestantes"].HeaderText = "Días restantes";
            dgvMembresias.ClearSelection();

            cargando = false;
        }

        private Membresia LeerFormulario()
        {
            Membresia membresia = new Membresia();
            membresia.IdMembresia = idSeleccionado;
            membresia.IdMiembro = cboMiembro.SelectedValue is int idMiembro ? idMiembro : 0;
            membresia.IdTipoMembresia = cboTipo.SelectedValue is int idTipo ? idTipo : 0;
            membresia.IdEntrenador = idEntrenadorActual;
            membresia.FechaInicio = dtpFechaInicio.Value.Date;
            return membresia;
        }

        private void MostrarMembresia(Membresia membresia)
        {
            cargando = true;
            idSeleccionado = membresia.IdMembresia;
            idEntrenadorActual = membresia.IdEntrenador;
            cboMiembro.SelectedValue = membresia.IdMiembro;
            cboTipo.SelectedValue = membresia.IdTipoMembresia;
            dtpFechaInicio.Value = membresia.FechaInicio;
            txtPrecio.Text = membresia.PrecioAcordado.ToString("0.##");
            cargando = false;

            lblVencimiento.Text = membresia.FechaVencimiento.ToString("dd/MM/yyyy");
            errorProvider.Clear();
            btnGuardar.Text = "Actualizar";
            btnEliminar.Enabled = true;
        }

        private void LimpiarFormulario()
        {
            cargando = true;
            idSeleccionado = 0;
            idEntrenadorActual = null;
            cboMiembro.SelectedIndex = -1;
            cboTipo.SelectedIndex = tipos.Count > 0 ? 0 : -1;
            dtpFechaInicio.Value = DateTime.Today;
            cargando = false;

            ActualizarVencimiento();
            ProponerPrecio();
            errorProvider.Clear();
            btnGuardar.Text = "Guardar";
            btnEliminar.Enabled = false;
            dgvMembresias.ClearSelection();
            cboMiembro.Focus();
        }

        // Muestra la fecha de vencimiento calculada según el plan y la fecha de inicio
        private void ActualizarVencimiento()
        {
            TipoMembresia? tipo = ObtenerTipoSeleccionado();
            lblVencimiento.Text = tipo == null
                ? "-"
                : logica.CalcularVencimiento(dtpFechaInicio.Value, tipo).ToString("dd/MM/yyyy");
        }

        // Propone el precio de lista del plan como precio acordado
        private void ProponerPrecio()
        {
            TipoMembresia? tipo = ObtenerTipoSeleccionado();
            txtPrecio.Text = tipo == null ? "" : tipo.Precio.ToString("0.##");
        }

        private TipoMembresia? ObtenerTipoSeleccionado()
        {
            return cboTipo.SelectedValue is int idTipo
                ? tipos.Find(t => t.IdTipoMembresia == idTipo)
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
                case "Miembro": return cboMiembro;
                case "Tipo": return cboTipo;
                case "Precio": return txtPrecio;
                case "FechaInicio": return dtpFechaInicio;
                default: return null;
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}