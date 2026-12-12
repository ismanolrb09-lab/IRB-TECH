using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IRB_TECH.Modelos;
using IRB_TECH.Negocio;
using IRB_TECH.Utilidades;

namespace IRB_TECH
{
    public partial class FrmGarantias : Form
    {
        private readonly CajaServicio _caja = new CajaServicio();
        private List<GarantiaInfo> _todas = new List<GarantiaInfo>();

        public FrmGarantias()
        {
            InitializeComponent();
            Load += FrmGarantias_Load;
            mnuVolver.Click += mnuVolver_Click;
            txtBuscar.TextChanged += Filtrar;
            cboEstado.SelectedIndexChanged += Filtrar;
        }

        private void FrmGarantias_Load(object sender, EventArgs e)
        {
            dgvGarantias.Columns.Add("Imei", "IMEI");
            dgvGarantias.Columns.Add("Equipo", "Equipo");
            dgvGarantias.Columns.Add("Cliente", "Cliente");
            dgvGarantias.Columns.Add("Vence", "Vence");
            dgvGarantias.Columns.Add("Dias", "Días restantes");
            dgvGarantias.Columns.Add("Estado", "Estado");

            cboEstado.Items.Add("Todas");
            cboEstado.Items.Add("Vigentes");
            cboEstado.Items.Add("Vencidas");
            cboEstado.SelectedIndex = 0;

            CargarGarantias();
        }

        private void mnuVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CargarGarantias()
        {
            try
            {
                _todas = _caja.ObtenerGarantias();
                MostrarGarantias();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filtrar(object sender, EventArgs e)
        {
            MostrarGarantias();
        }

        // Una fila por cada equipo vendido: vigente si hoy no ha pasado la fecha de vencimiento
        private void MostrarGarantias()
        {
            dgvGarantias.Rows.Clear();

            string texto = txtBuscar.Text.Trim();
            int vigentes = 0;
            int vencidas = 0;

            foreach (GarantiaInfo g in _todas)
            {
                bool vigente = DateTime.Today <= g.Vence;

                if (cboEstado.SelectedIndex == 1 && !vigente)
                    continue;
                if (cboEstado.SelectedIndex == 2 && vigente)
                    continue;

                if (texto != "" && !g.Imei.ContieneIgnorandoCase(texto)
                                && !g.Equipo.ContieneIgnorandoCase(texto)
                                && !g.NombreCliente.ContieneIgnorandoCase(texto))
                    continue;

                int dias = (g.Vence.Date - DateTime.Today).Days;
                int fila = dgvGarantias.Rows.Add(g.Imei, g.Equipo, g.NombreCliente,
                                                 g.Vence.ToString("dd/MM/yyyy"),
                                                 vigente ? dias.ToString() : "-",
                                                 vigente ? "VIGENTE" : "VENCIDA");

                DataGridViewCell celdaEstado = dgvGarantias.Rows[fila].Cells["Estado"];
                celdaEstado.Style.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                celdaEstado.Style.ForeColor = vigente ? Color.FromArgb(15, 110, 86) : Color.FromArgb(178, 58, 42);

                if (vigente)
                    vigentes++;
                else
                    vencidas++;
            }

            lblResumen.Text = "Vigentes: " + vigentes + "   |   Vencidas: " + vencidas;
        }
    }
}
