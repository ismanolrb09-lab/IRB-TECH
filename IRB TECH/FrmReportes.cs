using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using IRB_TECH.Modelos;
using IRB_TECH.Negocio;
using IRB_TECH.Utilidades;

namespace IRB_TECH
{
    public partial class FrmReportes : Form
    {
        private readonly InventarioServicio _inventario = new InventarioServicio();
        private readonly CajaServicio _caja = new CajaServicio();
        private readonly ReporteServicio _reporte = new ReporteServicio();
        private readonly ExportacionServicio _exportacion = new ExportacionServicio();

        public FrmReportes()
        {
            InitializeComponent();
            Load += FrmReportes_Load;
            mnuVolver.Click += mnuVolver_Click;
            btnInventario.Click += btnInventario_Click;
            btnVentas.Click += btnVentas_Click;
            btnGarantias.Click += btnGarantias_Click;
            btnExportar.Click += btnExportar_Click;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            pgbExportar.Minimum = 0;
            pgbExportar.Maximum = 100;
            pgbExportar.Value = 0;
            lblEstado.Text = "Elige un reporte para verlo en la tabla.";
        }

        private void mnuVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        //

        // Deja la tabla vacia y con las columnas del reporte
        private void Preparar(string[] titulos)
        {
            dgvReporte.Rows.Clear();
            dgvReporte.Columns.Clear();

            foreach (string titulo in titulos)
            {
                dgvReporte.Columns.Add(titulo, titulo);
            }
        }

        private void AlinearDerecha(params int[] columnas)
        {
            foreach (int numero in columnas)
            {
                dgvReporte.Columns[numero].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvReporte.Columns[numero].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        //Reportes en pantalla
        private void btnInventario_Click(object sender, EventArgs e)
        {
            try
            {
                _inventario.Cargar();
                List<Equipo> equipos = _inventario.ObtenerTodos();

                // Las columnas salen del atributo [Reporteable] (reflection) en ReporteServicio
                Preparar(_reporte.Encabezado().Split(new string[] { " | " }, StringSplitOptions.None));

                decimal total = 0;
                foreach (Equipo equipo in equipos)
                {
                    dgvReporte.Rows.Add(_reporte.LineaEquipo(equipo).Split(new string[] { " | " }, StringSplitOptions.None));
                    total += equipo.Precio;
                }

                AlinearDerecha(5);
                lblEstado.Text = "Inventario: " + equipos.Count + " equipo(s)  |  Valor total: " + total.ToDinero();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVentas_Click(object sender, EventArgs e)
        {
            try
            {
                List<Factura> facturas = _caja.ObtenerFacturas();
                Preparar(new string[] { "Factura", "Fecha", "Cliente", "Subtotal", "Descuento", "ITBIS", "Total" });

                decimal totalVendido = 0;
                foreach (Factura f in facturas)
                {
                    dgvReporte.Rows.Add("#" + f.VentaId, f.Fecha.ToString("dd/MM/yyyy"), f.NombreCliente,
                                        f.Subtotal.ToDinero(), f.Descuento.ToDinero(), f.Itbis.ToDinero(), f.Total.ToDinero());
                    totalVendido += f.Total;
                }

                AlinearDerecha(3, 4, 5, 6);
                lblEstado.Text = "Ventas: " + facturas.Count + "  |  Total vendido: " + totalVendido.ToDinero();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGarantias_Click(object sender, EventArgs e)
        {
            try
            {
                List<GarantiaInfo> garantias = _caja.ObtenerGarantias();
                Preparar(new string[] { "Equipo", "IMEI", "Cliente", "Vence", "Estado" });

                int vigentes = 0;
                foreach (GarantiaInfo g in garantias)
                {
                    bool vigente = DateTime.Today <= g.Vence;
                    if (vigente)
                        vigentes++;

                    dgvReporte.Rows.Add(g.Equipo, g.Imei, g.NombreCliente, g.Vence.ToString("dd/MM/yyyy"),
                                        vigente ? "VIGENTE" : "VENCIDA");
                }

                lblEstado.Text = "Garantías: " + garantias.Count + "  |  Vigentes: " + vigentes;
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Exportar (async/await con barra de progreso)

        private async void btnExportar_Click(object sender, EventArgs e)
        {
            string ruta;
            using (SaveFileDialog dialogo = new SaveFileDialog())
            {
                dialogo.Filter = "Archivo de texto (*.txt)|*.txt";
                dialogo.FileName = "inventario.txt";

                if (dialogo.ShowDialog() != DialogResult.OK)
                    return;

                ruta = dialogo.FileName;
            }

            btnExportar.Enabled = false;
            pgbExportar.Value = 0;
            lblEstado.Text = "Exportando...";

            try
            {
                _inventario.Cargar();
                List<Equipo> equipos = _inventario.ObtenerTodos();

                if (equipos.Count == 0)
                {
                    lblEstado.Text = "No hay equipos para exportar.";
                    return;
                }

                //Progress avisa a la barra mientras la tarea corre
                Progress<int> progreso = new Progress<int>(valor =>
                {
                    if (IsDisposed)
                        return;

                    pgbExportar.Value = valor;
                    lblEstado.Text = "Exportando... " + valor + "%";
                });

                await _exportacion.ExportarInventarioAsync(ruta, equipos, progreso);

                lblEstado.Text = "Exportado en: " + ruta;
                MessageBox.Show("Inventario exportado correctamente.", "Listo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException)
            {
                lblEstado.Text = "No se pudo exportar.";
                MessageBox.Show("No tienes permiso para guardar en esa ubicación.", "Error al exportar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IOException)
            {
                lblEstado.Text = "No se pudo exportar.";
                MessageBox.Show("No se pudo escribir el archivo. ¿Está abierto en otro programa?", "Error al exportar",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                lblEstado.Text = "No se pudo exportar.";
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed)
                    btnExportar.Enabled = true;
            }
        }
    }
}
