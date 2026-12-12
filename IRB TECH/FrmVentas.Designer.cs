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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mnuVolver = new System.Windows.Forms.ToolStripMenuItem();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblcedulaa = new System.Windows.Forms.Label();
            this.lblclientee = new System.Windows.Forms.Label();
            this.cboCliente = new System.Windows.Forms.ComboBox();
            this.lblClienteEstado = new System.Windows.Forms.Label();
            this.lblequiposdispoblee = new System.Windows.Forms.Label();
            this.dgvDisponibles = new System.Windows.Forms.DataGridView();
            this.btnAgregarCarrito = new System.Windows.Forms.Button();
            this.btnQuitar = new System.Windows.Forms.Button();
            this.lblventaactuall = new System.Windows.Forms.Label();
            this.lstCarrito = new System.Windows.Forms.ListBox();
            this.lblformadepagoo = new System.Windows.Forms.Label();
            this.cboPago = new System.Windows.Forms.ComboBox();
            this.lblSubtotal = new System.Windows.Forms.Label();
            this.lblDescuento = new System.Windows.Forms.Label();
            this.lblItbis = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnVender = new System.Windows.Forms.Button();
            this.lblAviso = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisponibles)).BeginInit();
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
            this.mnuVolver.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.mnuVolver.Size = new System.Drawing.Size(65, 24);
            this.mnuVolver.Text = "Volver";
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblTitulo.Location = new System.Drawing.Point(24, 36);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(157, 32);
            this.lblTitulo.TabIndex = 1;
            this.lblTitulo.Text = "Nueva venta";
            // 
            // lblcedulaa
            // 
            this.lblcedulaa.AutoSize = false;
            this.lblcedulaa.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcedulaa.Location = new System.Drawing.Point(24, 88);
            this.lblcedulaa.Name = "lblcedulaa";
            this.lblcedulaa.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblcedulaa.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblcedulaa.ForeColor = System.Drawing.Color.White;
            this.lblcedulaa.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblcedulaa.Size = new System.Drawing.Size(1232, 26);
            this.lblcedulaa.TabIndex = 2;
            this.lblcedulaa.Text = "Cliente";
            // 
            // lblclientee
            // 
            this.lblclientee.AutoSize = true;
            this.lblclientee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblclientee.Location = new System.Drawing.Point(24, 122);
            this.lblclientee.Name = "lblclientee";
            this.lblclientee.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblclientee.Size = new System.Drawing.Size(142, 20);
            this.lblclientee.TabIndex = 3;
            this.lblclientee.Text = "Busca al cliente: escribe su nombre o elígelo de la lista";
            // 
            // cboCliente
            // 
            this.cboCliente.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.cboCliente.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems;
            this.cboCliente.FormattingEnabled = true;
            this.cboCliente.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboCliente.Location = new System.Drawing.Point(24, 144);
            this.cboCliente.MaxLength = 80;
            this.cboCliente.Name = "cboCliente";
            this.cboCliente.Size = new System.Drawing.Size(460, 28);
            this.cboCliente.TabIndex = 4;
            // 
            // 
            // 
            // 
            // 
            // 
            // 
            // lblClienteEstado
            // 
            this.lblClienteEstado.AutoSize = true;
            this.lblClienteEstado.Location = new System.Drawing.Point(504, 148);
            this.lblClienteEstado.Name = "lblClienteEstado";
            this.lblClienteEstado.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.lblClienteEstado.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClienteEstado.Size = new System.Drawing.Size(0, 13);
            this.lblClienteEstado.TabIndex = 11;
            // 
            // lblequiposdispoblee
            // 
            this.lblequiposdispoblee.AutoSize = false;
            this.lblequiposdispoblee.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblequiposdispoblee.Location = new System.Drawing.Point(24, 190);
            this.lblequiposdispoblee.Name = "lblequiposdispoblee";
            this.lblequiposdispoblee.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblequiposdispoblee.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblequiposdispoblee.ForeColor = System.Drawing.Color.White;
            this.lblequiposdispoblee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblequiposdispoblee.Size = new System.Drawing.Size(436, 26);
            this.lblequiposdispoblee.TabIndex = 12;
            this.lblequiposdispoblee.Text = "Equipos disponibles";
            // 
            // dgvDisponibles
            // 
            this.dgvDisponibles.AllowUserToAddRows = false;
            this.dgvDisponibles.AllowUserToDeleteRows = false;
            this.dgvDisponibles.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(246)))), ((int)(((byte)(251)))));
            this.dgvDisponibles.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvDisponibles.BackgroundColor = System.Drawing.Color.White;
            this.dgvDisponibles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvDisponibles.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvDisponibles.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            this.dgvDisponibles.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvDisponibles.ColumnHeadersHeight = 34;
            this.dgvDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvDisponibles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(206)))), ((int)(((byte)(203)))), ((int)(((byte)(246)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            dataGridViewCellStyle3.Padding = new System.Windows.Forms.Padding(4, 0, 0, 0);
            this.dgvDisponibles.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvDisponibles.EnableHeadersVisualStyles = false;
            this.dgvDisponibles.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(223)))), ((int)(((byte)(240)))));
            this.dgvDisponibles.Location = new System.Drawing.Point(24, 218);
            this.dgvDisponibles.MultiSelect = false;
            this.dgvDisponibles.Name = "dgvDisponibles";
            this.dgvDisponibles.ReadOnly = true;
            this.dgvDisponibles.RowHeadersVisible = false;
            this.dgvDisponibles.RowTemplate.Height = 30;
            this.dgvDisponibles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDisponibles.Size = new System.Drawing.Size(436, 422);
            this.dgvDisponibles.TabIndex = 13;
            // 
            // btnAgregarCarrito
            // 
            this.btnAgregarCarrito.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.btnAgregarCarrito.FlatAppearance.BorderSize = 0;
            this.btnAgregarCarrito.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarCarrito.Location = new System.Drawing.Point(472, 383);
            this.btnAgregarCarrito.Name = "btnAgregarCarrito";
            this.btnAgregarCarrito.ForeColor = System.Drawing.Color.White;
            this.btnAgregarCarrito.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAgregarCarrito.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(98)))), ((int)(((byte)(205)))));
            this.btnAgregarCarrito.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAgregarCarrito.Size = new System.Drawing.Size(44, 40);
            this.btnAgregarCarrito.TabIndex = 14;
            this.btnAgregarCarrito.Text = ">>";
            this.btnAgregarCarrito.UseVisualStyleBackColor = false;
            // 
            // btnQuitar
            // 
            this.btnQuitar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(83)))), ((int)(((byte)(74)))), ((int)(((byte)(183)))));
            this.btnQuitar.FlatAppearance.BorderSize = 0;
            this.btnQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitar.Location = new System.Drawing.Point(472, 435);
            this.btnQuitar.Name = "btnQuitar";
            this.btnQuitar.ForeColor = System.Drawing.Color.White;
            this.btnQuitar.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuitar.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(106)))), ((int)(((byte)(98)))), ((int)(((byte)(205)))));
            this.btnQuitar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnQuitar.Size = new System.Drawing.Size(44, 40);
            this.btnQuitar.TabIndex = 15;
            this.btnQuitar.Text = "<<";
            this.btnQuitar.UseVisualStyleBackColor = false;
            // 
            // lblventaactuall
            // 
            this.lblventaactuall.AutoSize = false;
            this.lblventaactuall.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblventaactuall.Location = new System.Drawing.Point(528, 190);
            this.lblventaactuall.Name = "lblventaactuall";
            this.lblventaactuall.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblventaactuall.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblventaactuall.ForeColor = System.Drawing.Color.White;
            this.lblventaactuall.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblventaactuall.Size = new System.Drawing.Size(436, 26);
            this.lblventaactuall.TabIndex = 16;
            this.lblventaactuall.Text = "Venta actual";
            // 
            // lstCarrito
            // 
            this.lstCarrito.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lstCarrito.FormattingEnabled = true;
            this.lstCarrito.IntegralHeight = false;
            this.lstCarrito.ItemHeight = 19;
            this.lstCarrito.Location = new System.Drawing.Point(528, 218);
            this.lstCarrito.Name = "lstCarrito";
            this.lstCarrito.BackColor = System.Drawing.Color.White;
            this.lstCarrito.Size = new System.Drawing.Size(436, 422);
            this.lstCarrito.TabIndex = 17;
            // 
            // lblformadepagoo
            // 
            this.lblformadepagoo.AutoSize = false;
            this.lblformadepagoo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblformadepagoo.Location = new System.Drawing.Point(976, 190);
            this.lblformadepagoo.Name = "lblformadepagoo";
            this.lblformadepagoo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblformadepagoo.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
            this.lblformadepagoo.ForeColor = System.Drawing.Color.White;
            this.lblformadepagoo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(33)))), ((int)(((byte)(92)))));
            this.lblformadepagoo.Size = new System.Drawing.Size(280, 26);
            this.lblformadepagoo.TabIndex = 18;
            this.lblformadepagoo.Text = "Pago y resumen";
            // 
            // cboPago
            // 
            this.cboPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboPago.FormattingEnabled = true;
            this.cboPago.Location = new System.Drawing.Point(976, 224);
            this.cboPago.Name = "cboPago";
            this.cboPago.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboPago.Size = new System.Drawing.Size(280, 28);
            this.cboPago.TabIndex = 19;
            // 
            // lblSubtotal
            // 
            this.lblSubtotal.Location = new System.Drawing.Point(978, 280);
            this.lblSubtotal.Name = "lblSubtotal";
            this.lblSubtotal.AutoSize = false;
            this.lblSubtotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblSubtotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtotal.Size = new System.Drawing.Size(280, 24);
            this.lblSubtotal.TabIndex = 20;
            this.lblSubtotal.Text = "label1";
            // 
            // lblDescuento
            // 
            this.lblDescuento.Location = new System.Drawing.Point(978, 308);
            this.lblDescuento.Name = "lblDescuento";
            this.lblDescuento.AutoSize = false;
            this.lblDescuento.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(178)))), ((int)(((byte)(58)))), ((int)(((byte)(42)))));
            this.lblDescuento.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescuento.Size = new System.Drawing.Size(280, 24);
            this.lblDescuento.TabIndex = 21;
            this.lblDescuento.Text = "label1";
            // 
            // lblItbis
            // 
            this.lblItbis.Location = new System.Drawing.Point(978, 336);
            this.lblItbis.Name = "lblItbis";
            this.lblItbis.AutoSize = false;
            this.lblItbis.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(44)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblItbis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItbis.Size = new System.Drawing.Size(280, 24);
            this.lblItbis.TabIndex = 22;
            this.lblItbis.Text = "label1";
            // 
            // lblTotal
            // 
            this.lblTotal.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.White;
            this.lblTotal.Location = new System.Drawing.Point(976, 512);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.AutoSize = false;
            this.lblTotal.Size = new System.Drawing.Size(280, 62);
            this.lblTotal.TabIndex = 23;
            this.lblTotal.Text = "label1";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnVender
            // 
            this.btnVender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(110)))), ((int)(((byte)(86)))));
            this.btnVender.FlatAppearance.BorderSize = 0;
            this.btnVender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVender.Location = new System.Drawing.Point(976, 590);
            this.btnVender.Name = "btnVender";
            this.btnVender.ForeColor = System.Drawing.Color.White;
            this.btnVender.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVender.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(158)))), ((int)(((byte)(117)))));
            this.btnVender.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVender.Size = new System.Drawing.Size(280, 50);
            this.btnVender.TabIndex = 24;
            this.btnVender.Text = "Registrar venta";
            this.btnVender.UseVisualStyleBackColor = false;
            // 
            // lblAviso
            // 
            this.lblAviso.AutoSize = false;
            this.lblAviso.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAviso.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(52)))), ((int)(((byte)(44)))));
            this.lblAviso.Location = new System.Drawing.Point(24, 660);
            this.lblAviso.Name = "lblAviso";
            this.lblAviso.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblAviso.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lblAviso.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(225)))), ((int)(((byte)(245)))), ((int)(((byte)(238)))));
            this.lblAviso.Size = new System.Drawing.Size(1232, 40);
            this.lblAviso.TabIndex = 25;
            // 
            // FrmVentas
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(249)))), ((int)(((byte)(245)))));
            this.ClientSize = new System.Drawing.Size(1280, 720);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Controls.Add(this.lblAviso);
            this.Controls.Add(this.btnVender);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblItbis);
            this.Controls.Add(this.lblDescuento);
            this.Controls.Add(this.lblSubtotal);
            this.Controls.Add(this.cboPago);
            this.Controls.Add(this.lblformadepagoo);
            this.Controls.Add(this.lstCarrito);
            this.Controls.Add(this.lblventaactuall);
            this.Controls.Add(this.btnQuitar);
            this.Controls.Add(this.btnAgregarCarrito);
            this.Controls.Add(this.dgvDisponibles);
            this.Controls.Add(this.lblequiposdispoblee);
            this.Controls.Add(this.lblClienteEstado);
            this.Controls.Add(this.cboCliente);
            this.Controls.Add(this.lblclientee);
            this.Controls.Add(this.lblcedulaa);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1200, 680);
            this.Name = "FrmVentas";
            this.Text = "Nueva venta";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDisponibles)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mnuVolver;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblcedulaa;
        private System.Windows.Forms.Label lblclientee;
        private System.Windows.Forms.ComboBox cboCliente;
        private System.Windows.Forms.Label lblClienteEstado;
        private System.Windows.Forms.Label lblequiposdispoblee;
        private System.Windows.Forms.DataGridView dgvDisponibles;
        private System.Windows.Forms.Button btnAgregarCarrito;
        private System.Windows.Forms.Button btnQuitar;
        private System.Windows.Forms.Label lblventaactuall;
        private System.Windows.Forms.ListBox lstCarrito;
        private System.Windows.Forms.Label lblformadepagoo;
        private System.Windows.Forms.ComboBox cboPago;
        private System.Windows.Forms.Label lblSubtotal;
        private System.Windows.Forms.Label lblDescuento;
        private System.Windows.Forms.Label lblItbis;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnVender;
        private System.Windows.Forms.Label lblAviso;
    }
}