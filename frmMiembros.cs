using GymControl.Logica;

namespace GymControl
{
    public partial class frmMiembros : Form
    {
        private readonly MiembroLogica logica = new MiembroLogica();
        private List<Miembro> miembros = new List<Miembro>();
        private int idSeleccionado = 0;          // 0 significa "miembro nuevo"
        private bool actualizandoGrid = false;   // evita reaccionar mientras se recarga la tabla

        public frmMiembros()
        {
            InitializeComponent();
        }

        private void frmMiembros_Load(object sender, EventArgs e)
        {
            dtpFechaNacimiento.MaxDate = DateTime.Today;
            CargarMiembros("");
            LimpiarFormulario();
        }

        // ---------- Eventos: solo llaman a métodos con responsabilidades claras ----------

        private void btnNuevo_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            GuardarMiembro();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            EliminarMiembro();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            CargarMiembros(txtBuscar.Text);
        }

        private void dtpFechaNacimiento_ValueChanged(object sender, EventArgs e)
        {
            ActualizarEdad();
        }

        private void dgvMiembros_SelectionChanged(object sender, EventArgs e)
        {
            if (actualizandoGrid || dgvMiembros.CurrentRow == null || !dgvMiembros.CurrentRow.Selected)
            {
                return;
            }

            int id = (int)dgvMiembros.CurrentRow.Cells["IdMiembro"].Value;
            Miembro? seleccionado = miembros.Find(m => m.IdMiembro == id);
            if (seleccionado != null)
            {
                MostrarMiembro(seleccionado);
            }
        }

        // ---------- Operaciones ----------

        private void CargarMiembros(string texto)
        {
            try
            {
                miembros = texto.Trim() == "" ? logica.ObtenerTodos() : logica.Buscar(texto);
                MostrarEnTabla();
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo consultar la información de los miembros.\n\n" + ex.Message);
            }
        }

        private void GuardarMiembro()
        {
            Miembro miembro = LeerFormulario();
            bool esNuevo = miembro.IdMiembro == 0;

            try
            {
                Dictionary<string, string> errores = logica.Guardar(miembro);

                if (errores.Count > 0)
                {
                    MostrarErrores(errores);
                    MessageBox.Show("Revise los campos marcados con error.", "Datos no válidos",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                MessageBox.Show(esNuevo ? "Miembro registrado correctamente." : "Miembro actualizado correctamente.",
                    "Operación exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                CargarMiembros(txtBuscar.Text);
                LimpiarFormulario();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo guardar el miembro.\n\n" + ex.Message);
            }
        }

        private void EliminarMiembro()
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un miembro de la tabla para eliminarlo.", "Advertencia",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de que desea eliminar a " + txtNombre.Text + " " + txtApellidos.Text + "?",
                "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                logica.Eliminar(idSeleccionado);
                MessageBox.Show("Miembro eliminado correctamente.", "Operación exitosa",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarMiembros(txtBuscar.Text);
                LimpiarFormulario();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Operación no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MostrarError("No se pudo eliminar el miembro.\n\n" + ex.Message);
            }
        }

        // ---------- Apoyo de la interfaz ----------

        private void MostrarEnTabla()
        {
            actualizandoGrid = true;

            dgvMiembros.DataSource = miembros.Select(m => new
            {
                m.IdMiembro,
                m.Cedula,
                Nombre = m.NombreCompleto,
                m.Edad,
                m.Telefono,
                m.Correo,
                Estado = m.Activo ? "Activo" : "Inactivo"
            }).ToList();

            dgvMiembros.Columns["IdMiembro"].Visible = false;
            dgvMiembros.Columns["Cedula"].HeaderText = "Cédula";
            dgvMiembros.Columns["Telefono"].HeaderText = "Teléfono";
            dgvMiembros.ClearSelection();

            actualizandoGrid = false;
        }

        private Miembro LeerFormulario()
        {
            Miembro miembro = new Miembro();
            miembro.IdMiembro = idSeleccionado;
            miembro.Cedula = txtCedula.Text;
            miembro.Nombre = txtNombre.Text;
            miembro.Apellidos = txtApellidos.Text;
            miembro.Telefono = txtTelefono.Text;
            miembro.FechaNacimiento = dtpFechaNacimiento.Value.Date;
            miembro.Correo = txtCorreo.Text;
            miembro.Activo = chkActivo.Checked;
            return miembro;
        }

        private void MostrarMiembro(Miembro miembro)
        {
            idSeleccionado = miembro.IdMiembro;
            txtCedula.Text = miembro.Cedula;
            txtNombre.Text = miembro.Nombre;
            txtApellidos.Text = miembro.Apellidos;
            txtTelefono.Text = miembro.Telefono;
            txtCorreo.Text = miembro.Correo;
            chkActivo.Checked = miembro.Activo;

            DateTime fecha = miembro.FechaNacimiento;
            if (fecha > dtpFechaNacimiento.MaxDate) fecha = dtpFechaNacimiento.MaxDate;
            if (fecha < dtpFechaNacimiento.MinDate) fecha = dtpFechaNacimiento.MinDate;
            dtpFechaNacimiento.Value = fecha;

            ActualizarEdad();
            errorProvider.Clear();
            btnGuardar.Text = "Actualizar";
            btnEliminar.Enabled = true;
        }

        private void LimpiarFormulario()
        {
            idSeleccionado = 0;
            txtCedula.Clear();
            txtNombre.Clear();
            txtApellidos.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            chkActivo.Checked = true;
            dtpFechaNacimiento.Value = DateTime.Today.AddYears(-18);

            ActualizarEdad();
            errorProvider.Clear();
            btnGuardar.Text = "Guardar";
            btnEliminar.Enabled = false;
            dgvMiembros.ClearSelection();
            txtCedula.Focus();
        }

        // Reutiliza el valor calculado Edad de la clase Miembro
        private void ActualizarEdad()
        {
            Miembro temporal = new Miembro();
            temporal.FechaNacimiento = dtpFechaNacimiento.Value;
            lblEdad.Text = temporal.Edad + " años";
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
                case "Cedula": return txtCedula;
                case "Nombre": return txtNombre;
                case "Apellidos": return txtApellidos;
                case "FechaNacimiento": return dtpFechaNacimiento;
                case "Telefono": return txtTelefono;
                case "Correo": return txtCorreo;
                default: return null;
            }
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(mensaje, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}