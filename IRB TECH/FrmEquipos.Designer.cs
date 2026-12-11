namespace IRB_TECH
{
    partial class FrmEquipos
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
            this.menuSuperior = new System.Windows.Forms.MenuStrip();
            this.mnuVolver = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lbllbuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblestadoo = new System.Windows.Forms.Label();
            this.cboEstado = new System.Windows.Forms.ComboBox();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.dgvEquipos = new System.Windows.Forms.DataGridView();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblnuevoequipoo = new System.Windows.Forms.Label();
            this.imeii = new System.Windows.Forms.Label();
            this.txtImei = new System.Windows.Forms.TextBox();
            this.lblmarcaa = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblmodeloo = new System.Windows.Forms.Label();
            this.txtModelo = new System.Windows.Forms.TextBox();
            this.lblcondicionn = new System.Windows.Forms.Label();
            this.cboCondicion = new System.Windows.Forms.ComboBox();
            this.lblalmacenamientoo = new System.Windows.Forms.Label();
            this.nudAlmacenamiento = new System.Windows.Forms.NumericUpDown();
            this.lblprecioo = new System.Windows.Forms.Label();
            this.txtPrecio = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.menuSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlmacenamiento)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Location = new System.Drawing.Point(0, 28);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1280, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuSuperior
            // 
            this.menuSuperior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.menuSuperior.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.menuSuperior.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mnuVolver});
            this.menuSuperior.Location = new System.Drawing.Point(0, 0);
            this.menuSuperior.Name = "menuSuperior";
            this.menuSuperior.Size = new System.Drawing.Size(1280, 28);
            this.menuSuperior.TabIndex = 1;
            this.menuSuperior.Text = "menuStrip2";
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
            this.lblTitulo.Size = new System.Drawing.Size(105, 32);
            this.lblTitulo.TabIndex = 2;
            this.lblTitulo.Text = "Equipos";
            // 
            // lbllbuscar
            // 
            this.lbllbuscar.AutoSize = true;
            this.lbllbuscar.Location = new System.Drawing.Point(24, 90);
            this.lbllbuscar.Name = "lbllbuscar";
            this.lbllbuscar.Size = new System.Drawing.Size(40, 13);
            this.lbllbuscar.TabIndex = 3;
            this.lbllbuscar.Text = "Buscar";
            // 
            // txtBuscar
            // 
            this.txtBuscar.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBuscar.Location = new System.Drawing.Point(24, 112);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(100, 27);
            this.txtBuscar.TabIndex = 4;
            // 
            // lblestadoo
            // 
            this.lblestadoo.AutoSize = true;
            this.lblestadoo.Location = new System.Drawing.Point(370, 90);
            this.lblestadoo.Name = "lblestadoo";
            this.lblestadoo.Size = new System.Drawing.Size(40, 13);
            this.lblestadoo.TabIndex = 5;
            this.lblestadoo.Text = "Estado";
            // 
            // cboEstado
            // 
            this.cboEstado.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstado.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboEstado.FormattingEnabled = true;
            this.cboEstado.Location = new System.Drawing.Point(370, 112);
            this.cboEstado.Name = "cboEstado";
            this.cboEstado.Size = new System.Drawing.Size(121, 28);
            this.cboEstado.TabIndex = 6;
            // 
            // btnOrdenar
            // 
            this.btnOrdenar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.btnOrdenar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOrdenar.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrdenar.Location = new System.Drawing.Point(580, 108);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(190, 34);
            this.btnOrdenar.TabIndex = 7;
            this.btnOrdenar.Text = "Ordenar por precio";
            this.btnOrdenar.UseVisualStyleBackColor = false;
            // 
            // dgvEquipos
            // 
            this.dgvEquipos.AllowUserToAddRows = false;
            this.dgvEquipos.AllowUserToDeleteRows = false;
            this.dgvEquipos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvEquipos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvEquipos.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvEquipos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvEquipos.EnableHeadersVisualStyles = false;
            this.dgvEquipos.Location = new System.Drawing.Point(24, 160);
            this.dgvEquipos.MultiSelect = false;
            this.dgvEquipos.Name = "dgvEquipos";
            this.dgvEquipos.ReadOnly = true;
            this.dgvEquipos.RowHeadersVisible = false;
            this.dgvEquipos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEquipos.Size = new System.Drawing.Size(1232, 400);
            this.dgvEquipos.TabIndex = 8;
            // 
            // lblTotal
            // 
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(24, 568);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(13, 13);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "0";
            // 
            // lblnuevoequipoo
            // 
            this.lblnuevoequipoo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblnuevoequipoo.AutoSize = true;
            this.lblnuevoequipoo.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnuevoequipoo.Location = new System.Drawing.Point(24, 600);
            this.lblnuevoequipoo.Name = "lblnuevoequipoo";
            this.lblnuevoequipoo.Size = new System.Drawing.Size(107, 20);
            this.lblnuevoequipoo.TabIndex = 10;
            this.lblnuevoequipoo.Text = "Nuevo equipo";
            // 
            // imeii
            // 
            this.imeii.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.imeii.AutoSize = true;
            this.imeii.Location = new System.Drawing.Point(24, 628);
            this.imeii.Name = "imeii";
            this.imeii.Size = new System.Drawing.Size(29, 13);
            this.imeii.TabIndex = 11;
            this.imeii.Text = "IMEI";
            // 
            // txtImei
            // 
            this.txtImei.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtImei.Location = new System.Drawing.Point(24, 650);
            this.txtImei.MaxLength = 15;
            this.txtImei.Name = "txtImei";
            this.txtImei.Size = new System.Drawing.Size(100, 20);
            this.txtImei.TabIndex = 12;
            // 
            // lblmarcaa
            // 
            this.lblmarcaa.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblmarcaa.AutoSize = true;
            this.lblmarcaa.Location = new System.Drawing.Point(224, 628);
            this.lblmarcaa.Name = "lblmarcaa";
            this.lblmarcaa.Size = new System.Drawing.Size(37, 13);
            this.lblmarcaa.TabIndex = 13;
            this.lblmarcaa.Text = "Marca";
            // 
            // txtMarca
            // 
            this.txtMarca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtMarca.Location = new System.Drawing.Point(224, 650);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(100, 20);
            this.txtMarca.TabIndex = 14;
            // 
            // lblmodeloo
            // 
            this.lblmodeloo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblmodeloo.AutoSize = true;
            this.lblmodeloo.Location = new System.Drawing.Point(424, 628);
            this.lblmodeloo.Name = "lblmodeloo";
            this.lblmodeloo.Size = new System.Drawing.Size(42, 13);
            this.lblmodeloo.TabIndex = 15;
            this.lblmodeloo.Text = "Modelo";
            // 
            // txtModelo
            // 
            this.txtModelo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtModelo.Location = new System.Drawing.Point(424, 650);
            this.txtModelo.Name = "txtModelo";
            this.txtModelo.Size = new System.Drawing.Size(100, 20);
            this.txtModelo.TabIndex = 16;
            // 
            // lblcondicionn
            // 
            this.lblcondicionn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblcondicionn.AutoSize = true;
            this.lblcondicionn.Location = new System.Drawing.Point(644, 628);
            this.lblcondicionn.Name = "lblcondicionn";
            this.lblcondicionn.Size = new System.Drawing.Size(54, 13);
            this.lblcondicionn.TabIndex = 17;
            this.lblcondicionn.Text = "Condición";
            // 
            // cboCondicion
            // 
            this.cboCondicion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cboCondicion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCondicion.FormattingEnabled = true;
            this.cboCondicion.Location = new System.Drawing.Point(644, 650);
            this.cboCondicion.Name = "cboCondicion";
            this.cboCondicion.Size = new System.Drawing.Size(121, 21);
            this.cboCondicion.TabIndex = 18;
            // 
            // lblalmacenamientoo
            // 
            this.lblalmacenamientoo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblalmacenamientoo.AutoSize = true;
            this.lblalmacenamientoo.Location = new System.Drawing.Point(804, 628);
            this.lblalmacenamientoo.Name = "lblalmacenamientoo";
            this.lblalmacenamientoo.Size = new System.Drawing.Size(109, 13);
            this.lblalmacenamientoo.TabIndex = 19;
            this.lblalmacenamientoo.Text = "Almacenamiento (GB)";
            // 
            // nudAlmacenamiento
            // 
            this.nudAlmacenamiento.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.nudAlmacenamiento.Location = new System.Drawing.Point(804, 650);
            this.nudAlmacenamiento.Maximum = new decimal(new int[] {
            2048,
            0,
            0,
            0});
            this.nudAlmacenamiento.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAlmacenamiento.Name = "nudAlmacenamiento";
            this.nudAlmacenamiento.Size = new System.Drawing.Size(120, 20);
            this.nudAlmacenamiento.TabIndex = 20;
            this.nudAlmacenamiento.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            // 
            // lblprecioo
            // 
            this.lblprecioo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblprecioo.AutoSize = true;
            this.lblprecioo.Location = new System.Drawing.Point(944, 628);
            this.lblprecioo.Name = "lblprecioo";
            this.lblprecioo.Size = new System.Drawing.Size(37, 13);
            this.lblprecioo.TabIndex = 21;
            this.lblprecioo.Text = "Precio";
            // 
            // txtPrecio
            // 
            this.txtPrecio.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.txtPrecio.Location = new System.Drawing.Point(944, 650);
            this.txtPrecio.Name = "txtPrecio";
            this.txtPrecio.Size = new System.Drawing.Size(100, 20);
            this.txtPrecio.TabIndex = 22;
            // 
            // btnAgregar
            // 
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAgregar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Location = new System.Drawing.Point(1094, 643);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(150, 36);
            this.btnAgregar.TabIndex = 23;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(42)))));
            this.btnEliminar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEliminar.FlatAppearance.BorderSize = 0;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnEliminar.Location = new System.Drawing.Point(790, 108);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(190, 34);
            this.btnEliminar.TabIndex = 24;
            this.btnEliminar.Text = "Eliminar seleccionado";
            this.btnEliminar.UseVisualStyleBackColor = false;
            // 
            // FrmEquipos
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(239)))), ((int)(((byte)(232)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.txtPrecio);
            this.Controls.Add(this.lblprecioo);
            this.Controls.Add(this.nudAlmacenamiento);
            this.Controls.Add(this.lblalmacenamientoo);
            this.Controls.Add(this.cboCondicion);
            this.Controls.Add(this.lblcondicionn);
            this.Controls.Add(this.txtModelo);
            this.Controls.Add(this.lblmodeloo);
            this.Controls.Add(this.txtMarca);
            this.Controls.Add(this.lblmarcaa);
            this.Controls.Add(this.txtImei);
            this.Controls.Add(this.imeii);
            this.Controls.Add(this.lblnuevoequipoo);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.dgvEquipos);
            this.Controls.Add(this.btnOrdenar);
            this.Controls.Add(this.cboEstado);
            this.Controls.Add(this.lblestadoo);
            this.Controls.Add(this.txtBuscar);
            this.Controls.Add(this.lbllbuscar);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.menuSuperior);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "FrmEquipos";
            this.Text = "Equipos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuSuperior.ResumeLayout(false);
            this.menuSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEquipos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudAlmacenamiento)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.MenuStrip menuSuperior;
        private System.Windows.Forms.ToolStripMenuItem mnuVolver;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lbllbuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblestadoo;
        private System.Windows.Forms.ComboBox cboEstado;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.DataGridView dgvEquipos;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblnuevoequipoo;
        private System.Windows.Forms.Label imeii;
        private System.Windows.Forms.TextBox txtImei;
        private System.Windows.Forms.Label lblmarcaa;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblmodeloo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Label lblcondicionn;
        private System.Windows.Forms.ComboBox cboCondicion;
        private System.Windows.Forms.Label lblalmacenamientoo;
        private System.Windows.Forms.NumericUpDown nudAlmacenamiento;
        private System.Windows.Forms.Label lblprecioo;
        private System.Windows.Forms.TextBox txtPrecio;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEliminar;
    }
}