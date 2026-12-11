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

        public FrmPrincipal()
        {
            InitializeComponent();
            Load += FrmPrincipal_Load;
            mnuEquipos.Click += mnuEquipos_Click;
            mnuVentas.Click += mnuVentas_Click;
            mnuReportes.Click += mnuReportes_Click;
            mnuSalir.Click += mnuSalir_Click;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            lblBienvenida.Text = "Bienvenido, " + Sesion.Actual.NombreCompleto;
            CargarResumen();
        }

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

        // Muestra una barra de bloques por cada marca (ciclo sobre el Dictionary)
        private void MostrarMarcas(Dictionary<string, int> resumen)
        {
            lstMarcas.Items.Clear();

            int maximo = 1;
            foreach (KeyValuePair<string, int> par in resumen)
            {
                if (par.Value > maximo)
                    maximo = par.Value;
            }

            foreach (KeyValuePair<string, int> par in resumen)
            {
                int largo = par.Value * 40 / maximo;
                if (largo < 1)
                    largo = 1;

                lstMarcas.Items.Add(par.Key.PadRight(14) + new string('\u2588', largo) + "  " + par.Value);
            }
        }

        private void mnuEquipos_Click(object sender, EventArgs e)
        {
            using (FrmEquipos formulario = new FrmEquipos())
            {
                formulario.ShowDialog();
            }
            CargarResumen();
        }

        private void mnuVentas_Click(object sender, EventArgs e)
        {
            using (FrmVentas formulario = new FrmVentas())
            {
                formulario.ShowDialog();
            }
            CargarResumen();
        }

        private void mnuReportes_Click(object sender, EventArgs e)
        {
            using (FrmReportes formulario = new FrmReportes())
            {
                formulario.ShowDialog();
            }
        }

        private void mnuSalir_Click(object sender, EventArgs e)
        {
            BitacoraServicio.Registrar(Sesion.Actual.NombreUsuario, "LOGOUT");
            Close();
        }
    }
}