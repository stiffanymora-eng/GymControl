namespace GymControl
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        // ---------- Eventos del menú: solo abren el módulo correspondiente ----------

        private void mnuMiembros_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmMiembros());
        }

        private void mnuMembresias_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmMembresias());
        }

        private void mnuPagos_Click(object sender, EventArgs e)
        {
            AbrirFormulario(new frmPagos());
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show("¿Desea cerrar el sistema?", "Salir",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Abre un módulo y libera sus recursos al cerrarlo
        private void AbrirFormulario(Form formulario)
        {
            using (formulario)
            {
                formulario.ShowDialog(this);
            }
        }
    }
}
