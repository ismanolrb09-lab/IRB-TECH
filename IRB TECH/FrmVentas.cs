using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using IRB_TECH.Modelos;
using IRB_TECH.Negocio;
using IRB_TECH.Utilidades;

namespace IRB_TECH
{
    public partial class FrmVentas : Form
    {
        private readonly InventarioServicio _inventario = new InventarioServicio();
        private readonly ClienteServicio _clientes = new ClienteServicio();
        private readonly CajaServicio _caja = new CajaServicio();
        private readonly List<Equipo> _carrito = new List<Equipo>();
        private List<Equipo> _disponibles = new List<Equipo>();
        private List<Cliente> _listaClientes = new List<Cliente>();
        private Cliente _clienteActual;

        public FrmVentas()
        {
            InitializeComponent();
            Load += FrmVentas_Load;
            Resize += FrmVentas_Resize;
            mnuVolver.Click += mnuVolver_Click;
            cboCliente.TextChanged += CambioCliente;
            btnAgregarCarrito.Click += btnAgregarCarrito_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnVender.Click += btnVender_Click;
            cboPago.SelectedIndexChanged += CambioPago;

            // El evento propio tiene DOSSS suscriptores
            _caja.VentaRegistrada += RegistrarEnBitacora;
            _caja.VentaRegistrada += MostrarAviso;
        }

        private void FrmVentas_Load(object sender, EventArgs e)
        {
            foreach (string nombre in Enum.GetNames(typeof(TipoPago)))
            {
                cboPago.Items.Add(nombre);
            }
            cboPago.SelectedIndex = 0;

            lblAviso.Text = "";
            lblAviso.Visible = false;
            lblClienteEstado.Text = "";
            Acomodar();
            CargarClientes();
            CargarDisponibles();
        }

        private void FrmVentas_Resize(object sender, EventArgs e)
        {
            Acomodar();
        }

        private void mnuVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Acomoda los controles segun el tamaño de la ventana (así no queda vacío en pantalla completa)
        private void Acomodar()
        {
            int ancho = ClientSize.Width;
            int alto = ClientSize.Height;

            int margen = 24;
            int anchoResumen = 280;
            int anchoBotones = 44;
            int hueco = 12;

            int util = ancho - margen * 2;
            int anchoLista = (util - anchoResumen - anchoBotones - hueco * 3) / 2;

            int xLista = margen;
            int xBotones = xLista + anchoLista + hueco;
            int xCarrito = xBotones + anchoBotones + hueco;
            int xResumen = ancho - margen - anchoResumen;

            int yBarras = 190;
            int yListas = yBarras + 28;
            int altoListas = alto - yListas - 80;
            int yMedio = yListas + altoListas / 2;

            //Cliente (ancho completo)
            lblcedulaa.SetBounds(margen, 88, util, 26);
            lblclientee.Location = new Point(margen, 122);
            cboCliente.SetBounds(margen, 144, 460, 28);
            lblClienteEstado.Location = new Point(margen + 480, 148);

            //Equipos disponibles | botones | venta actual
            lblequiposdispoblee.SetBounds(xLista, yBarras, anchoLista, 26);
            dgvDisponibles.SetBounds(xLista, yListas, anchoLista, altoListas);
            btnAgregarCarrito.SetBounds(xBotones, yMedio - 46, anchoBotones, 40);
            btnQuitar.SetBounds(xBotones, yMedio + 6, anchoBotones, 40);
            lblventaactuall.SetBounds(xCarrito, yBarras, anchoLista, 26);
            lstCarrito.SetBounds(xCarrito, yListas, anchoLista, altoListas);

            //Pago y resumen (a la derecha)
            lblformadepagoo.SetBounds(xResumen, yBarras, anchoResumen, 26);
            cboPago.SetBounds(xResumen, yListas + 6, anchoResumen, 28);
            lblSubtotal.SetBounds(xResumen + 2, yListas + 62, anchoResumen, 24);
            lblDescuento.SetBounds(xResumen + 2, yListas + 90, anchoResumen, 24);
            lblItbis.SetBounds(xResumen + 2, yListas + 118, anchoResumen, 24);
            btnVender.SetBounds(xResumen, yListas + altoListas - 50, anchoResumen, 50);
            lblTotal.SetBounds(xResumen, yListas + altoListas - 128, anchoResumen, 62);

            //Aviso abajo, ancho completo
            lblAviso.SetBounds(margen, alto - 60, util, 40);
        }

        private void CargarClientes()
        {
            try
            {
                _listaClientes = _clientes.Listar();
                cboCliente.Items.Clear();
                foreach (Cliente cliente in _listaClientes)
                {
                    cboCliente.Items.Add(cliente.Nombre + " - " + cliente.Cedula);
                }

                if (_listaClientes.Count == 0)
                    lblClienteEstado.Text = "No hay clientes registrados.";
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudieron cargar los clientes.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Devuelve el cliente elegido en la lista (o null si lo escrito no coincide con ninguno)
        private Cliente ClienteSeleccionado()
        {
            int posicion = cboCliente.FindStringExact(cboCliente.Text);
            if (posicion < 0 || posicion >= _listaClientes.Count)
                return null;

            return _listaClientes[posicion];
        }

        private void CambioCliente(object sender, EventArgs e)
        {
            _clienteActual = ClienteSeleccionado();

            if (_clienteActual != null)
            {
                string telefono = _clienteActual.Telefono == "" ? "sin teléfono" : _clienteActual.Telefono;
                lblClienteEstado.Text = "Cédula: " + _clienteActual.Cedula + "   |   Teléfono: " + telefono;
            }
            else if (cboCliente.Text.Length > 0)
            {
                lblClienteEstado.Text = "Elige un cliente de la lista.";
            }
            else
            {
                lblClienteEstado.Text = "";
            }
        }

        private void CargarDisponibles()
        {
            try
            {
                _inventario.Cargar();
                _disponibles = new List<Equipo>();
                foreach (Equipo equipo in _inventario.Disponibles())
                {
                    _disponibles.Add(equipo);
                }
                MostrarDisponibles();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Muestra la lista de disponibles en la tabla (DataGridView)
        private void MostrarDisponibles()
        {
            dgvDisponibles.DataSource = null;
            dgvDisponibles.DataSource = _disponibles;

            dgvDisponibles.Columns["Estado"].Visible = false;
            dgvDisponibles.Columns["MesesGarantia"].Visible = false;

            dgvDisponibles.Columns["Imei"].HeaderText = "IMEI";
            dgvDisponibles.Columns["Condicion"].HeaderText = "Condición";
            dgvDisponibles.Columns["Almacenamiento"].HeaderText = "GB";
            dgvDisponibles.Columns["Precio"].DefaultCellStyle.Format = "N2";
            dgvDisponibles.Columns["Precio"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvDisponibles.Columns["Precio"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvDisponibles.Columns["Imei"].FillWeight = 24;
            dgvDisponibles.Columns["Marca"].FillWeight = 15;
            dgvDisponibles.Columns["Modelo"].FillWeight = 20;
            dgvDisponibles.Columns["Condicion"].FillWeight = 14;
            dgvDisponibles.Columns["Almacenamiento"].FillWeight = 9;
            dgvDisponibles.Columns["Precio"].FillWeight = 18;
        }

        //Carrito
        private void btnAgregarCarrito_Click(object sender, EventArgs e)
        {
            if (dgvDisponibles.CurrentRow == null)
                return;

            Equipo seleccionado = dgvDisponibles.CurrentRow.DataBoundItem as Equipo;
            if (seleccionado == null)
                return;

            _carrito.Add(seleccionado);
            _disponibles.Remove(seleccionado);
            MostrarDisponibles();
            lstCarrito.Items.Add(seleccionado);
            ActualizarTotales();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            Equipo seleccionado = lstCarrito.SelectedItem as Equipo;
            if (seleccionado == null)
                return;

            _carrito.Remove(seleccionado);
            lstCarrito.Items.Remove(seleccionado);
            _disponibles.Add(seleccionado);
            MostrarDisponibles();
            ActualizarTotales();
        }

        private void CambioPago(object sender, EventArgs e)
        {
            ActualizarTotales();
        }

        private void ActualizarTotales()
        {
            if (cboPago.SelectedIndex < 0)
                return;

            TipoPago pago = (TipoPago)Enum.Parse(typeof(TipoPago), cboPago.Text);

            decimal subtotal, descuento, itbis, total;
            _caja.CalcularTotales(_carrito, pago, out subtotal, out descuento, out itbis, out total);

            lblSubtotal.Text = "Subtotal: " + subtotal.ToDinero();
            lblDescuento.Text = "Descuento: " + descuento.ToDinero();
            lblItbis.Text = "ITBIS 18%: " + itbis.ToDinero();
            lblTotal.Text = "TOTAL: " + total.ToDinero();
        }

        //Venta
        private void btnVender_Click(object sender, EventArgs e)
        {
            try
            {
                _clienteActual = ClienteSeleccionado();
                TipoPago pago = (TipoPago)Enum.Parse(typeof(TipoPago), cboPago.Text);
                Factura factura = _caja.Vender(_clienteActual, _carrito, pago);

                MessageBox.Show("Venta registrada.\nFactura #" + factura.VentaId + "\n" + _caja.DescribirPago(pago) +
                                "\nTotal: " + factura.Total.ToDinero(),
                                "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _carrito.Clear();
                lstCarrito.Items.Clear();
                cboCliente.SelectedIndex = -1;
                cboCliente.Text = "";
                CargarDisponibles();
                ActualizarTotales();
            }
            catch (EquipoNoDisponibleException ex)
            {
                MessageBox.Show(ex.Message, "Equipo no disponible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (VentaInvalidaException ex)
            {
                MessageBox.Show(ex.Message, "Venta inválida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo guardar la venta en la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Suscriptores del evento VentaRegistrada
        private void RegistrarEnBitacora(object sender, VentaRegistradaEventArgs e)
        {
            BitacoraServicio.Registrar(Sesion.Actual.NombreUsuario, "VENTA",
                "Factura " + e.Factura.VentaId + " por " + e.Factura.Total.ToDinero() +
                " (" + e.Cantidad + " equipo(s))");
        }

        private void MostrarAviso(object sender, VentaRegistradaEventArgs e)
        {
            lblAviso.Text = "Venta #" + e.Factura.VentaId + " registrada a " +
                            e.Factura.NombreCliente + " por " + e.Factura.Total.ToDinero();
            lblAviso.Visible = true;
        }
    }
}
