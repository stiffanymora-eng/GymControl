#nullable disable
namespace GymControl
{
    partial class frmPagos
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            grpDatos = new GroupBox();
            lblMembresia = new Label();
            cboMembresia = new ComboBox();
            lblSaldoTitulo = new Label();
            lblSaldo = new Label();
            lblMonto = new Label();
            txtMonto = new TextBox();
            lblMetodo = new Label();
            cboMetodo = new ComboBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            dgvPagos = new DataGridView();
            errorProvider = new ErrorProvider(components);
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // grpDatos
            // 
            grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDatos.Controls.Add(lblMembresia);
            grpDatos.Controls.Add(cboMembresia);
            grpDatos.Controls.Add(lblSaldoTitulo);
            grpDatos.Controls.Add(lblSaldo);
            grpDatos.Controls.Add(lblMonto);
            grpDatos.Controls.Add(txtMonto);
            grpDatos.Controls.Add(lblMetodo);
            grpDatos.Controls.Add(cboMetodo);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnEliminar);
            grpDatos.Location = new Point(12, 12);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(896, 165);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos del pago";
            // 
            // lblMembresia
            // 
            lblMembresia.AutoSize = true;
            lblMembresia.Location = new Point(20, 35);
            lblMembresia.Name = "lblMembresia";
            lblMembresia.Text = "Membresía:";
            // 
            // cboMembresia
            // 
            cboMembresia.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembresia.FormattingEnabled = true;
            cboMembresia.Location = new Point(150, 32);
            cboMembresia.Name = "cboMembresia";
            cboMembresia.Size = new Size(520, 28);
            cboMembresia.TabIndex = 0;
            // 
            // lblSaldoTitulo
            // 
            lblSaldoTitulo.AutoSize = true;
            lblSaldoTitulo.Location = new Point(20, 75);
            lblSaldoTitulo.Name = "lblSaldoTitulo";
            lblSaldoTitulo.Text = "Saldo pendiente:";
            // 
            // lblSaldo
            // 
            lblSaldo.AutoSize = true;
            lblSaldo.Location = new Point(150, 75);
            lblSaldo.Name = "lblSaldo";
            lblSaldo.Text = "-";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(20, 115);
            lblMonto.Name = "lblMonto";
            lblMonto.Text = "Monto:";
            // 
            // txtMonto
            // 
            txtMonto.Location = new Point(150, 112);
            txtMonto.Name = "txtMonto";
            txtMonto.Size = new Size(180, 27);
            txtMonto.TabIndex = 1;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Location = new Point(360, 115);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Text = "Método de pago:";
            // 
            // cboMetodo
            // 
            cboMetodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMetodo.FormattingEnabled = true;
            cboMetodo.Location = new Point(500, 112);
            cboMetodo.Name = "cboMetodo";
            cboMetodo.Size = new Size(170, 28);
            cboMetodo.TabIndex = 2;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(765, 30);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(110, 34);
            btnNuevo.TabIndex = 3;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(765, 75);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 34);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(765, 120);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 34);
            btnEliminar.TabIndex = 5;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(12, 198);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Text = "Buscar por miembro:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(190, 195);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(260, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // dgvPagos
            // 
            dgvPagos.AllowUserToAddRows = false;
            dgvPagos.AllowUserToDeleteRows = false;
            dgvPagos.AllowUserToResizeRows = false;
            dgvPagos.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPagos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Location = new Point(12, 235);
            dgvPagos.MultiSelect = false;
            dgvPagos.Name = "dgvPagos";
            dgvPagos.ReadOnly = true;
            dgvPagos.RowHeadersVisible = false;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.Size = new Size(896, 393);
            dgvPagos.TabIndex = 2;
            dgvPagos.SelectionChanged += dgvPagos_SelectionChanged;
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // frmPagos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 640);
            Controls.Add(grpDatos);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(dgvPagos);
            Name = "frmPagos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de pagos";
            Load += frmPagos_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDatos;
        private Label lblMembresia;
        private ComboBox cboMembresia;
        private Label lblSaldoTitulo;
        private Label lblSaldo;
        private Label lblMonto;
        private TextBox txtMonto;
        private Label lblMetodo;
        private ComboBox cboMetodo;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private DataGridView dgvPagos;
        private ErrorProvider errorProvider;
    }
}
