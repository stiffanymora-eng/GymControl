#nullable disable
namespace GymControl
{
    partial class frmMembresias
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
            lblMiembro = new Label();
            cboMiembro = new ComboBox();
            lblTipo = new Label();
            cboTipo = new ComboBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            lblFechaInicio = new Label();
            dtpFechaInicio = new DateTimePicker();
            lblVencimientoTitulo = new Label();
            lblVencimiento = new Label();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            lblEstado = new Label();
            cboFiltroEstado = new ComboBox();
            dgvMembresias = new DataGridView();
            errorProvider = new ErrorProvider(components);
            grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembresias).BeginInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
            SuspendLayout();
            // 
            // grpDatos
            // 
            grpDatos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            grpDatos.Controls.Add(lblMiembro);
            grpDatos.Controls.Add(cboMiembro);
            grpDatos.Controls.Add(lblTipo);
            grpDatos.Controls.Add(cboTipo);
            grpDatos.Controls.Add(lblPrecio);
            grpDatos.Controls.Add(txtPrecio);
            grpDatos.Controls.Add(lblFechaInicio);
            grpDatos.Controls.Add(dtpFechaInicio);
            grpDatos.Controls.Add(lblVencimientoTitulo);
            grpDatos.Controls.Add(lblVencimiento);
            grpDatos.Controls.Add(btnNuevo);
            grpDatos.Controls.Add(btnGuardar);
            grpDatos.Controls.Add(btnEliminar);
            grpDatos.Location = new Point(12, 12);
            grpDatos.Name = "grpDatos";
            grpDatos.Size = new Size(896, 165);
            grpDatos.TabIndex = 0;
            grpDatos.TabStop = false;
            grpDatos.Text = "Datos de la membresía";
            // 
            // lblMiembro
            // 
            lblMiembro.AutoSize = true;
            lblMiembro.Location = new Point(20, 35);
            lblMiembro.Name = "lblMiembro";
            lblMiembro.Text = "Miembro:";
            // 
            // cboMiembro
            // 
            cboMiembro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMiembro.FormattingEnabled = true;
            cboMiembro.Location = new Point(170, 32);
            cboMiembro.Name = "cboMiembro";
            cboMiembro.Size = new Size(240, 28);
            cboMiembro.TabIndex = 0;
            // 
            // lblTipo
            // 
            lblTipo.AutoSize = true;
            lblTipo.Location = new Point(20, 75);
            lblTipo.Name = "lblTipo";
            lblTipo.Text = "Tipo de membresía:";
            // 
            // cboTipo
            // 
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.FormattingEnabled = true;
            cboTipo.Location = new Point(170, 72);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(240, 28);
            cboTipo.TabIndex = 1;
            cboTipo.SelectedIndexChanged += cboTipo_SelectedIndexChanged;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(20, 115);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Text = "Precio acordado:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(170, 112);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(240, 27);
            txtPrecio.TabIndex = 2;
            // 
            // lblFechaInicio
            // 
            lblFechaInicio.AutoSize = true;
            lblFechaInicio.Location = new Point(440, 35);
            lblFechaInicio.Name = "lblFechaInicio";
            lblFechaInicio.Text = "Fecha de inicio:";
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(590, 32);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(150, 27);
            dtpFechaInicio.TabIndex = 3;
            dtpFechaInicio.ValueChanged += dtpFechaInicio_ValueChanged;
            // 
            // lblVencimientoTitulo
            // 
            lblVencimientoTitulo.AutoSize = true;
            lblVencimientoTitulo.Location = new Point(440, 75);
            lblVencimientoTitulo.Name = "lblVencimientoTitulo";
            lblVencimientoTitulo.Text = "Vence el:";
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Location = new Point(590, 75);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Text = "-";
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(765, 30);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(110, 34);
            btnNuevo.TabIndex = 4;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            btnNuevo.Click += btnNuevo_Click;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(765, 75);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(110, 34);
            btnGuardar.TabIndex = 5;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(765, 120);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(110, 34);
            btnEliminar.TabIndex = 6;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // lblBuscar
            // 
            lblBuscar.AutoSize = true;
            lblBuscar.Location = new Point(12, 198);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Text = "Buscar miembro:";
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(140, 195);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(220, 27);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.Location = new Point(390, 198);
            lblEstado.Name = "lblEstado";
            lblEstado.Text = "Estado:";
            // 
            // cboFiltroEstado
            // 
            cboFiltroEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFiltroEstado.FormattingEnabled = true;
            cboFiltroEstado.Location = new Point(450, 195);
            cboFiltroEstado.Name = "cboFiltroEstado";
            cboFiltroEstado.Size = new Size(150, 28);
            cboFiltroEstado.TabIndex = 2;
            cboFiltroEstado.SelectedIndexChanged += cboFiltroEstado_SelectedIndexChanged;
            // 
            // dgvMembresias
            // 
            dgvMembresias.AllowUserToAddRows = false;
            dgvMembresias.AllowUserToDeleteRows = false;
            dgvMembresias.AllowUserToResizeRows = false;
            dgvMembresias.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvMembresias.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMembresias.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMembresias.Location = new Point(12, 235);
            dgvMembresias.MultiSelect = false;
            dgvMembresias.Name = "dgvMembresias";
            dgvMembresias.ReadOnly = true;
            dgvMembresias.RowHeadersVisible = false;
            dgvMembresias.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMembresias.Size = new Size(896, 393);
            dgvMembresias.TabIndex = 3;
            dgvMembresias.SelectionChanged += dgvMembresias_SelectionChanged;
            // 
            // errorProvider
            // 
            errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
            errorProvider.ContainerControl = this;
            // 
            // frmMembresias
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(920, 640);
            Controls.Add(grpDatos);
            Controls.Add(lblBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(lblEstado);
            Controls.Add(cboFiltroEstado);
            Controls.Add(dgvMembresias);
            Name = "frmMembresias";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de membresías";
            Load += frmMembresias_Load;
            grpDatos.ResumeLayout(false);
            grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMembresias).EndInit();
            ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpDatos;
        private Label lblMiembro;
        private ComboBox cboMiembro;
        private Label lblTipo;
        private ComboBox cboTipo;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Label lblFechaInicio;
        private DateTimePicker dtpFechaInicio;
        private Label lblVencimientoTitulo;
        private Label lblVencimiento;
        private Button btnNuevo;
        private Button btnGuardar;
        private Button btnEliminar;
        private Label lblBuscar;
        private TextBox txtBuscar;
        private Label lblEstado;
        private ComboBox cboFiltroEstado;
        private DataGridView dgvMembresias;
        private ErrorProvider errorProvider;
    }
}