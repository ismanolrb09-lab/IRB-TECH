namespace IRB_TECH
{
    partial class FrmVentas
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuVolver = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblcedulaa = new System.Windows.Forms.Label();
            this.lblclientee = new System.Windows.Forms.Label();
            this.txtCedula = new System.Windows.Forms.TextBox();
            this.btnBuscarCliente = new System.Windows.Forms.Button();
            this.lblnombree = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lbltelefonoo = new System.Windows.Forms.Label();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.btnGuardarCliente = new System.Windows.Forms.Button();
            this.lblClienteEstado = new System.Windows.Forms.Label();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVolver});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1280, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuSuperior";
            // 
            // mnuVolver
            // 
            this.mnuVolver.ForeColor = System.Drawing.Color.White;
            this.mnuVolver.Name = "mnuVolver";
            this.mnuVolver.Size = new System.Drawing.Size(65, 24);
            this.mnuVolver.Text = "Volver";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblTitulo.Location = new System.Drawing.Point(24, 40);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(157, 32);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Nueva venta";
            // 
            // lblcedulaa
            // 
            this.lblcedulaa.AutoSize = true;
            this.lblcedulaa.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcedulaa.Location = new System.Drawing.Point(24, 88);
            this.lblcedulaa.Name = "lblcedulaa";
            this.lblcedulaa.Size = new System.Drawing.Size(57, 20);
            this.lblcedulaa.TabIndex = 2;
            this.lblcedulaa.Text = "Cliente";
            // 
            // lblclientee
            // 
            this.lblclientee.AutoSize = true;
            this.lblclientee.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblclientee.Location = new System.Drawing.Point(24, 115);
            this.lblclientee.Name = "lblclientee";
            this.lblclientee.Size = new System.Drawing.Size(142, 20);
            this.lblclientee.TabIndex = 3;
            this.lblclientee.Text = "Cédula (11 dígitos)";
            // 
            // txtCedula
            // 
            this.txtCedula.Location = new System.Drawing.Point(24, 137);
            this.txtCedula.MaxLength = 11;
            this.txtCedula.Name = "txtCedula";
            this.txtCedula.Size = new System.Drawing.Size(100, 20);
            this.txtCedula.TabIndex = 4;
            // 
            // btnBuscarCliente
            // 
            this.btnBuscarCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.btnBuscarCliente.FlatAppearance.BorderSize = 0;
            this.btnBuscarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBuscarCliente.Location = new System.Drawing.Point(220, 133);
            this.btnBuscarCliente.Name = "btnBuscarCliente";
            this.btnBuscarCliente.Size = new System.Drawing.Size(90, 30);
            this.btnBuscarCliente.TabIndex = 5;
            this.btnBuscarCliente.Text = "Buscar";
            this.btnBuscarCliente.UseVisualStyleBackColor = false;
            // 
            // lblnombree
            // 
            this.lblnombree.AutoSize = true;
            this.lblnombree.Location = new System.Drawing.Point(340, 115);
            this.lblnombree.Name = "lblnombree";
            this.lblnombree.Size = new System.Drawing.Size(44, 13);
            this.lblnombree.TabIndex = 6;
            this.lblnombree.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(340, 137);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(100, 20);
            this.txtNombre.TabIndex = 7;
            // 
            // lbltelefonoo
            // 
            this.lbltelefonoo.AutoSize = true;
            this.lbltelefonoo.Location = new System.Drawing.Point(660, 115);
            this.lbltelefonoo.Name = "lbltelefonoo";
            this.lbltelefonoo.Size = new System.Drawing.Size(49, 13);
            this.lbltelefonoo.TabIndex = 8;
            this.lbltelefonoo.Text = "Teléfono";
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(660, 137);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(100, 20);
            this.txtTelefono.TabIndex = 9;
            // 
            // btnGuardarCliente
            // 
            this.btnGuardarCliente.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.btnGuardarCliente.FlatAppearance.BorderSize = 0;
            this.btnGuardarCliente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarCliente.Location = new System.Drawing.Point(860, 133);
            this.btnGuardarCliente.Name = "btnGuardarCliente";
            this.btnGuardarCliente.Size = new System.Drawing.Size(140, 30);
            this.btnGuardarCliente.TabIndex = 10;
            this.btnGuardarCliente.Text = "Guardar cliente";
            this.btnGuardarCliente.UseVisualStyleBackColor = false;
            // 
            // lblClienteEstado
            // 
            this.lblClienteEstado.AutoSize = true;
            this.lblClienteEstado.Location = new System.Drawing.Point(24, 172);
            this.lblClienteEstado.Name = "lblClienteEstado";
            this.lblClienteEstado.Size = new System.Drawing.Size(0, 13);
            this.lblClienteEstado.TabIndex = 11;
            // 
            // FrmVentas
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(239)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.lblClienteEstado);
            this.Controls.Add(this.btnGuardarCliente);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.lbltelefonoo);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblnombree);
            this.Controls.Add(this.btnBuscarCliente);
            this.Controls.Add(this.txtCedula);
            this.Controls.Add(this.lblclientee);
            this.Controls.Add(this.lblcedulaa);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmVentas";
            this.Text = "Nueva venta";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuVolver;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblcedulaa;
        private System.Windows.Forms.Label lblclientee;
        private System.Windows.Forms.TextBox txtCedula;
        private System.Windows.Forms.Button btnBuscarCliente;
        private System.Windows.Forms.Label lblnombree;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lbltelefonoo;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Button btnGuardarCliente;
        private System.Windows.Forms.Label lblClienteEstado;
    }
}