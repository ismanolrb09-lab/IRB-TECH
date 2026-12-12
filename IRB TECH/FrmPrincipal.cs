using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using IRB_TECH.Negocio;
using IRB_TECH.Utilidades;

namespace IRB_TECH
{
    public partial class FrmPrincipal : Form
    {
        private readonly InventarioServicio _inventario = new InventarioServicio();

        private Form _hijoActual; // pantalla que esta abierta encima del dashboard
        private int _maximoMarca = 1; // para calcular el largo de las barras
        private int _altoMarcas = 140;

        private readonly Color[] _coloresBarras =
        {
            Color.FromArgb(83, 74, 183),
            Color.FromArgb(29, 158, 117),
            Color.FromArgb(216, 90, 48)
        };

        public FrmPrincipal()
        {
            InitializeComponent();
            Load += FrmPrincipal_Load;
            Resize += FrmPrincipal_Resize;
            mnuInicio.Click += mnuInicio_Click;
            mnuEquipos.Click += mnuEquipos_Click;
            mnuClientes.Click += mnuClientes_Click;
            mnuVentas.Click += mnuVentas_Click;
            mnuGarantias.Click += mnuGarantias_Click;
            mnuReportes.Click += mnuReportes_Click;
            mnuSalir.Click += mnuSalir_Click;
            lstMarcas.DrawItem += lstMarcas_DrawItem;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = "Bienvenido, " + Sesion.Actual.NombreCompleto;
            Resaltar(mnuInicio);
            CargarResumen();
            Acomodar();
        }

        private void FrmPrincipal_Resize(object sender, EventArgs e)
        {
            Acomodar();
        }

        //Acomoda el dashboard y la pantalla abierta segun el tamaño de la ventana
        private void Acomodar()
        {
            int izquierda = menuLateral.Width + 32;
            int ancho = ClientSize.Width - izquierda - 32;
            int hueco = 20;
            int anchoTarjeta = (ancho - hueco * 2) / 3;

            int x2 = izquierda + anchoTarjeta + hueco;
            int x3 = x2 + anchoTarjeta + hueco;

            lblBienvenida.Location = new Point(izquierda, 28);

            lblTituloTotal.SetBounds(izquierda, 100, anchoTarjeta, 38);
            lblTotal.SetBounds(izquierda, 138, anchoTarjeta, 84);
            lblTituloDisponibles.SetBounds(x2, 100, anchoTarjeta, 38);
            lblDisponibles.SetBounds(x2, 138, anchoTarjeta, 84);
            lblTituloValor.SetBounds(x3, 100, anchoTarjeta, 38);
            lblValor.SetBounds(x3, 138, anchoTarjeta, 84);

            label1.Location = new Point(izquierda, 258);
            lstMarcas.SetBounds(izquierda, 296, ancho, _altoMarcas);

            if (_hijoActual != null)
            {
                _hijoActual.SetBounds(menuLateral.Width, 0, ClientSize.Width - menuLateral.Width, ClientSize.Height);
            }
        }

        // Abrir pantallas encima del dashboard (el menu de la izquierda queda visible)

        private void AbrirEnPantalla(Form hijo, ToolStripMenuItem opcion)
        {
            CerrarHijo();

            // Se fija la fuente propia para que no herede la del menu principal
            hijo.Font = new Font(hijo.Font, hijo.Font.Style);

            hijo.TopLevel = false;
            hijo.FormBorderStyle = FormBorderStyle.None;
            hijo.WindowState = FormWindowState.Normal;
            hijo.MinimumSize = Size.Empty;
            hijo.FormClosed += Hijo_FormClosed;

            hijo.StartPosition = FormStartPosition.Manual;

            _hijoActual = hijo;
            MostrarTablero(false);// se esconde el dashboard mientras hay una pantalla abierta
            Controls.Add(hijo);
            Acomodar();
            hijo.BringToFront();
            hijo.Show();
            Acomodar(); // otra vez, ya con la pantalla visible

            Resaltar(opcion);
        }

        private void CerrarHijo()
        {
            if (_hijoActual != null)
                _hijoActual.Close();// dispara Hijo_FormClosed
        }

        private void Hijo_FormClosed(object sender, FormClosedEventArgs e)
        {
            Form hijo = (Form)sender;
            Controls.Remove(hijo);
            _hijoActual = null;

            MostrarTablero(true);
            Resaltar(mnuInicio);
            CargarResumen();
        }

        // Muestra u oculta las piezas del dashboard
        private void MostrarTablero(bool visible)
        {
            Control[] piezas = { lblBienvenida, lblTituloTotal, lblTotal, lblTituloDisponibles,
                                 lblDisponibles, lblTituloValor, lblValor, label1, lstMarcas };

            foreach (Control pieza in piezas)
            {
                pieza.Visible = visible;
            }
        }

        // Marca en el menu la opcion que esta activa
        private void Resaltar(ToolStripMenuItem activa)
        {
            ToolStripMenuItem[] opciones = { mnuInicio, mnuEquipos, mnuClientes, mnuVentas, mnuGarantias, mnuReportes };

            foreach (ToolStripMenuItem opcion in opciones)
            {
                opcion.BackColor = Color.FromArgb(206, 203, 246);
                opcion.ForeColor = Color.FromArgb(38, 33, 92);
            }

            activa.BackColor = Color.FromArgb(83, 74, 183);
            activa.ForeColor = Color.White;
        }

        //Dashboard

        private void CargarResumen()
        {
            try
            {
                _inventario.Cargar();

                lblTotal.Text = _inventario.Inventario.Cantidad.ToString();
                lblDisponibles.Text = _inventario.Disponibles().Count.ToString();
                lblValor.Text = _inventario.ValorDisponible().ToDinero();

                MostrarMarcas(_inventario.ResumenPorMarca());
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Una barra por cada marca (ciclo sobre el Dictionary); se dibujan en lstMarcas_DrawItem
        private void MostrarMarcas(Dictionary<string, int> resumen)
        {
            lstMarcas.Items.Clear();

            _maximoMarca = 1;
            foreach (KeyValuePair<string, int> par in resumen)
            {
                if (par.Value > _maximoMarca)
                    _maximoMarca = par.Value;

                lstMarcas.Items.Add(par);
            }

            _altoMarcas = Math.Max(140, lstMarcas.Items.Count * lstMarcas.ItemHeight + 4);
            Acomodar();
        }

        private void lstMarcas_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
                return;

            KeyValuePair<string, int> par = (KeyValuePair<string, int>)lstMarcas.Items[e.Index];

            e.Graphics.FillRectangle(Brushes.White, e.Bounds);

            int xBarra = e.Bounds.X + 160;
            int anchoMaximo = e.Bounds.Width - 160 - 90;
            int largo = par.Value * anchoMaximo / _maximoMarca;

            Rectangle barra = new Rectangle(xBarra, e.Bounds.Y + 10, largo, e.Bounds.Height - 20);
            using (SolidBrush pincel = new SolidBrush(_coloresBarras[e.Index % _coloresBarras.Length]))
            {
                e.Graphics.FillRectangle(pincel, barra);
            }

            int yTexto = e.Bounds.Y + (e.Bounds.Height - lstMarcas.Font.Height) / 2;
            TextRenderer.DrawText(e.Graphics, par.Key, lstMarcas.Font,
                                  new Point(e.Bounds.X + 18, yTexto), Color.FromArgb(44, 44, 42));
            TextRenderer.DrawText(e.Graphics, par.Value.ToString(), lstMarcas.Font,
                                  new Point(xBarra + largo + 12, yTexto), Color.FromArgb(38, 33, 92));

            e.Graphics.DrawLine(Pens.Gainsboro, e.Bounds.X + 12, e.Bounds.Bottom - 1,
                                e.Bounds.Right - 12, e.Bounds.Bottom - 1);
        }

        // Menu 

        private void mnuInicio_Click(object sender, EventArgs e)
        {
            CerrarHijo();
        }

        private void mnuEquipos_Click(object sender, EventArgs e)
        {
            AbrirEnPantalla(new FrmEquipos(), mnuEquipos);
        }

        private void mnuClientes_Click(object sender, EventArgs e)
        {
            AbrirEnPantalla(new FrmClientes(), mnuClientes);
        }

        private void mnuGarantias_Click(object sender, EventArgs e)
        {
            AbrirEnPantalla(new FrmGarantias(), mnuGarantias);
        }

        private void mnuVentas_Click(object sender, EventArgs e)
        {
            AbrirEnPantalla(new FrmVentas(), mnuVentas);
        }

        private void mnuReportes_Click(object sender, EventArgs e)
        {
            AbrirEnPantalla(new FrmReportes(), mnuReportes);
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            BitacoraServicio.Registrar(Sesion.Actual.NombreUsuario, "LOGOUT");
            Close();
        }
    }
}
