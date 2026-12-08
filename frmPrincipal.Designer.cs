#nullable disable
namespace GymControl
{
    partial class frmPrincipal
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
            menuPrincipal = new MenuStrip();
            mnuMiembros = new ToolStripMenuItem();
            mnuMembresias = new ToolStripMenuItem();
            mnuPagos = new ToolStripMenuItem();
            mnuSalir = new ToolStripMenuItem();
            lblTitulo = new Label();
            menuPrincipal.SuspendLayout();
            SuspendLayout();
            // 
            // menuPrincipal
            // 
            menuPrincipal.ImageScalingSize = new Size(20, 20);
            menuPrincipal.Items.AddRange(new ToolStripItem[] { mnuMiembros, mnuMembresias, mnuPagos, mnuSalir });
            menuPrincipal.Location = new Point(0, 0);
            menuPrincipal.Name = "menuPrincipal";
            menuPrincipal.Size = new Size(900, 28);
            menuPrincipal.TabIndex = 0;
            menuPrincipal.Text = "menuPrincipal";
            // 
            // mnuMiembros
            // 
            mnuMiembros.Name = "mnuMiembros";
            mnuMiembros.Size = new Size(87, 24);
            mnuMiembros.Text = "Miembros";
            mnuMiembros.Click += mnuMiembros_Click;
            // 
            // mnuMembresias
            // 
            mnuMembresias.Name = "mnuMembresias";
            mnuMembresias.Size = new Size(99, 24);
            mnuMembresias.Text = "Membresías";
            mnuMembresias.Click += mnuMembresias_Click;
            // 
            // mnuPagos
            // 
            mnuPagos.Name = "mnuPagos";
            mnuPagos.Size = new Size(62, 24);
            mnuPagos.Text = "Pagos";
            mnuPagos.Click += mnuPagos_Click;
            // 
            // mnuSalir
            // 
            mnuSalir.Name = "mnuSalir";
            mnuSalir.Size = new Size(55, 24);
            mnuSalir.Text = "Salir";
            mnuSalir.Click += mnuSalir_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitulo.Location = new Point(0, 28);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(900, 532);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "GymControl" + Environment.NewLine + "Sistema de gestión para gimnasio";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 560);
            Controls.Add(lblTitulo);
            Controls.Add(menuPrincipal);
            MainMenuStrip = menuPrincipal;
            Name = "frmPrincipal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "GymControl - Gestión de gimnasio";
            menuPrincipal.ResumeLayout(false);
            menuPrincipal.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuPrincipal;
        private ToolStripMenuItem mnuMiembros;
        private ToolStripMenuItem mnuMembresias;
        private ToolStripMenuItem mnuPagos;
        private ToolStripMenuItem mnuSalir;
        private Label lblTitulo;
    }
}
