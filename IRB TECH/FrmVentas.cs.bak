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
        private Cliente _clienteActual;

        public FrmVentas()
        {
            InitializeComponent();
            Load += FrmVentas_Load;
            mnuVolver.Click += mnuVolver_Click;
            btnBuscarCliente.Click += btnBuscarCliente_Click;
            btnGuardarCliente.Click += btnGuardarCliente_Click;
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
            lblClienteEstado.Text = "";
            CargarDisponibles();
        }

        private void mnuVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CargarDisponibles()
        {
            try
            {
                _inventario.Cargar();
                lstDisponibles.Items.Clear();
                foreach (Equipo equipo in _inventario.Disponibles())
                {
                    lstDisponibles.Items.Add(equipo);
                }
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Cliente
        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente cliente = _clientes.BuscarPorCedula(txtCedula.Text.Trim());

                if (cliente == null)
                {
                    _clienteActual = null;
                    txtNombre.Clear();
                    txtTelefono.Clear();
                    lblClienteEstado.Text = "Cliente nuevo: escribe nombre y teléfono y presiona Guardar cliente.";
                }
                else
                {
                    _clienteActual = cliente;
                    txtNombre.Text = cliente.Nombre;
                    txtTelefono.Text = cliente.Telefono;
                    lblClienteEstado.Text = "Cliente encontrado.";
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("Error con la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnGuardarCliente_Click(object sender, EventArgs e)
        {
            try
            {
                _clienteActual = _clientes.Registrar(txtCedula.Text.Trim(), txtNombre.Text, txtTelefono.Text);
                lblClienteEstado.Text = "Cliente guardado: " + _clienteActual.Nombre;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("Error con la base de datos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Carrito
        private void btnAgregarCarrito_Click(object sender, EventArgs e)
        {
            Equipo seleccionado = lstDisponibles.SelectedItem as Equipo;
            if (seleccionado == null)
                return;

            _carrito.Add(seleccionado);
            lstDisponibles.Items.Remove(seleccionado);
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
            lstDisponibles.Items.Add(seleccionado);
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
                TipoPago pago = (TipoPago)Enum.Parse(typeof(TipoPago), cboPago.Text);
                Factura factura = _caja.Vender(_clienteActual, _carrito, pago);

                MessageBox.Show("Venta registrada.\nFactura #" + factura.VentaId + "\nTotal: " + factura.Total.ToDinero(),
                                "Venta exitosa", MessageBoxButtons.OK, MessageBoxIcon.Information);

                _carrito.Clear();
                lstCarrito.Items.Clear();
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
        }
    }
}