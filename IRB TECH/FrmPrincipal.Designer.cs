namespace IRB_TECH
{
    partial class FrmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuLateral = new System.Windows.Forms.MenuStrip();
            this.mnuLogo = new System.Windows.Forms.ToolStripLabel();
            this.mnuInicio = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEquipos = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuClientes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuGarantias = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblTituloTotal = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTituloDisponibles = new System.Windows.Forms.Label();
            this.lblDisponibles = new System.Windows.Forms.Label();
            this.lblTituloValor = new System.Windows.Forms.Label();
            this.lblValor = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lstMarcas = new System.Windows.Forms.ListBox();
            this.menuLateral.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuLateral
            // 
            this.menuLateral.AutoSize = false;
            this.menuLateral.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.menuLateral.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuLateral.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuLateral.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuLogo,
            this.mnuInicio,
            this.mnuEquipos,
            this.mnuClientes,
            this.mnuVentas,
            this.mnuGarantias,
            this.mnuReportes,
            this.mnuSalir});
            this.menuLateral.Location = new System.Drawing.Point(0, 0);
            this.menuLateral.Name = "menuLateral";
            this.menuLateral.Size = new System.Drawing.Size(202, 1163);
            this.menuLateral.TabIndex = 0;
            this.menuLateral.Text = "menuStrip1";
            // 
            // mnuLogo
            // 
            this.mnuLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.mnuLogo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLogo.Name = "mnuLogo";
            this.mnuLogo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.mnuLogo.AutoSize = false;
            this.mnuLogo.ForeColor = System.Drawing.Color.White;
            this.mnuLogo.Padding = new System.Windows.Forms.Padding(10, 20, 10, 30);
            this.mnuLogo.Size = new System.Drawing.Size(195, 91);
            this.mnuLogo.Text = "IRB TECH";
            // 
            // mnuInicio
            // 
            this.mnuInicio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuInicio.Name = "mnuInicio";
            this.mnuInicio.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuInicio.Size = new System.Drawing.Size(195, 49);
            this.mnuInicio.Text = "Inicio";
            // 
            // mnuEquipos
            // 
            this.mnuEquipos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuEquipos.Name = "mnuEquipos";
            this.mnuEquipos.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuEquipos.Size = new System.Drawing.Size(195, 49);
            this.mnuEquipos.Text = "Equipos";
            // 
            // mnuClientes
            // 
            this.mnuClientes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuClientes.Name = "mnuClientes";
            this.mnuClientes.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuClientes.Size = new System.Drawing.Size(195, 49);
            this.mnuClientes.Text = "Clientes";
            // 
            // mnuVentas
            // 
            this.mnuVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuVentas.Name = "mnuVentas";
            this.mnuVentas.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuVentas.Size = new System.Drawing.Size(195, 49);
            this.mnuVentas.Text = "Nueva venta";
            // 
            // mnuGarantias
            // 
            this.mnuGarantias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuGarantias.Name = "mnuGarantias";
            this.mnuGarantias.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuGarantias.Size = new System.Drawing.Size(195, 49);
            this.mnuGarantias.Text = "Garantías";
            // 
            // mnuReportes
            // 
            this.mnuReportes.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuReportes.Name = "mnuReportes";
            this.mnuReportes.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuReportes.Size = new System.Drawing.Size(195, 49);
            this.mnuReportes.Text = "Reportes";
            // 
            // mnuSalir
            // 
            this.mnuSalir.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuSalir.Name = "mnuSalir";
            this.mnuSalir.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuSalir.Size = new System.Drawing.Size(195, 49);
            this.mnuSalir.Text = "Salir";
            // 
            // lblBienvenida
            // 
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBienvenida.Location = new System.Drawing.Point(234, 28);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblBienvenida.Size = new System.Drawing.Size(96, 37);
            this.lblBienvenida.TabIndex = 1;
            this.lblBienvenida.Text = "label1";
            // 
            // lblTituloTotal
            // 
            this.lblTituloTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblTituloTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(212)))), ((int)(((byte)(240)))));
            this.lblTituloTotal.Location = new System.Drawing.Point(234, 100);
            this.lblTituloTotal.Name = "lblTituloTotal";
            this.lblTituloTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloTotal.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTituloTotal.Size = new System.Drawing.Size(538, 38);
            this.lblTituloTotal.TabIndex = 2;
            this.lblTituloTotal.Text = "Equipos en inventario";
            this.lblTituloTotal.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(234, 138);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTotal.Size = new System.Drawing.Size(538, 84);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "0";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTituloDisponibles
            // 
            this.lblTituloDisponibles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.lblTituloDisponibles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(212)))), ((int)(((byte)(240)))));
            this.lblTituloDisponibles.Location = new System.Drawing.Point(792, 100);
            this.lblTituloDisponibles.Name = "lblTituloDisponibles";
            this.lblTituloDisponibles.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloDisponibles.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTituloDisponibles.Size = new System.Drawing.Size(538, 38);
            this.lblTituloDisponibles.TabIndex = 4;
            this.lblTituloDisponibles.Text = "Disponibles";
            this.lblTituloDisponibles.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblDisponibles
            // 
            this.lblDisponibles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.lblDisponibles.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisponibles.ForeColor = System.Drawing.Color.White;
            this.lblDisponibles.Location = new System.Drawing.Point(792, 138);
            this.lblDisponibles.Name = "lblDisponibles";
            this.lblDisponibles.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblDisponibles.Size = new System.Drawing.Size(538, 84);
            this.lblDisponibles.TabIndex = 5;
            this.lblDisponibles.Text = "0";
            this.lblDisponibles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblTituloValor
            // 
            this.lblTituloValor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.lblTituloValor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(214)))), ((int)(((byte)(212)))), ((int)(((byte)(240)))));
            this.lblTituloValor.Location = new System.Drawing.Point(1350, 100);
            this.lblTituloValor.Name = "lblTituloValor";
            this.lblTituloValor.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloValor.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblTituloValor.Size = new System.Drawing.Size(538, 38);
            this.lblTituloValor.TabIndex = 6;
            this.lblTituloValor.Text = "Valor disponible";
            this.lblTituloValor.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblValor
            // 
            this.lblValor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.lblValor.Font = new System.Drawing.Font("Segoe UI", 28F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValor.ForeColor = System.Drawing.Color.White;
            this.lblValor.Location = new System.Drawing.Point(1350, 138);
            this.lblValor.Name = "lblValor";
            this.lblValor.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.lblValor.Size = new System.Drawing.Size(538, 84);
            this.lblValor.TabIndex = 7;
            this.lblValor.Text = "RD$ 0.00";
            this.lblValor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(234, 258);
            this.label1.Name = "label1";
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.label1.AutoSize = true;
            this.label1.Size = new System.Drawing.Size(169, 27);
            this.label1.TabIndex = 8;
            this.label1.Text = "Equipos por marca";
            // 
            // lstMarcas
            // 
            this.lstMarcas.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstMarcas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.lstMarcas.FormattingEnabled = true;
            this.lstMarcas.IntegralHeight = false;
            this.lstMarcas.ItemHeight = 44;
            this.lstMarcas.Location = new System.Drawing.Point(234, 296);
            this.lstMarcas.Name = "lstMarcas";
            this.lstMarcas.BackColor = System.Drawing.Color.White;
            this.lstMarcas.SelectionMode = System.Windows.Forms.SelectionMode.None;
            this.lstMarcas.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstMarcas.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstMarcas.Size = new System.Drawing.Size(1654, 176);
            this.lstMarcas.TabIndex = 9;
            // 
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(249)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1920, 1163);
            this.Controls.Add(this.lstMarcas);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblValor);
            this.Controls.Add(this.lblTituloValor);
            this.Controls.Add(this.lblDisponibles);
            this.Controls.Add(this.lblTituloDisponibles);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTituloTotal);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.menuLateral);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuLateral;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.MinimumSize = new System.Drawing.Size(1000, 600);
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "IRB TECH - Tienda de celulares";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuLateral.ResumeLayout(false);
            this.menuLateral.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuLateral;
        private System.Windows.Forms.ToolStripLabel mnuLogo;
        private System.Windows.Forms.ToolStripMenuItem mnuInicio;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipos;
        private System.Windows.Forms.ToolStripMenuItem mnuClientes;
        private System.Windows.Forms.ToolStripMenuItem mnuVentas;
        private System.Windows.Forms.ToolStripMenuItem mnuGarantias;
        private System.Windows.Forms.ToolStripMenuItem mnuReportes;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblTituloTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTituloDisponibles;
        private System.Windows.Forms.Label lblDisponibles;
        private System.Windows.Forms.Label lblTituloValor;
        private System.Windows.Forms.Label lblValor;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ListBox lstMarcas;
    }
}