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
            this.mnuLogo = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuEquipos = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.mnuSalir = new System.Windows.Forms.ToolStripMenuItem();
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
            this.mnuEquipos,
            this.mnuVentas,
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
            this.mnuLogo.BackColor = System.Drawing.Color.White;
            this.mnuLogo.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mnuLogo.Name = "mnuLogo";
            this.mnuLogo.Padding = new System.Windows.Forms.Padding(10, 20, 10, 30);
            this.mnuLogo.Size = new System.Drawing.Size(195, 91);
            this.mnuLogo.Text = "IRB TECH";
            // 
            // mnuEquipos
            // 
            this.mnuEquipos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuEquipos.Name = "mnuEquipos";
            this.mnuEquipos.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuEquipos.Size = new System.Drawing.Size(195, 49);
            this.mnuEquipos.Text = "Equipos";
            // 
            // mnuVentas
            // 
            this.mnuVentas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            this.mnuVentas.Name = "mnuVentas";
            this.mnuVentas.Padding = new System.Windows.Forms.Padding(10, 12, 10, 12);
            this.mnuVentas.Size = new System.Drawing.Size(195, 49);
            this.mnuVentas.Text = "Nueva venta";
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
            // FrmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(239)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1920, 1163);
            this.Controls.Add(this.menuLateral);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MainMenuStrip = this.menuLateral;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmPrincipal";
            this.Text = "IRB TECH - Tienda de celulares";
            this.menuLateral.ResumeLayout(false);
            this.menuLateral.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuLateral;
        private System.Windows.Forms.ToolStripMenuItem mnuLogo;
        private System.Windows.Forms.ToolStripMenuItem mnuEquipos;
        private System.Windows.Forms.ToolStripMenuItem mnuVentas;
        private System.Windows.Forms.ToolStripMenuItem mnuReportes;
        private System.Windows.Forms.ToolStripMenuItem mnuSalir;
    }
}