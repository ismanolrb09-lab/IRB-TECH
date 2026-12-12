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
    public partial class FrmClientes : Form
    {
        private readonly ClienteServicio _servicio = new ClienteServicio();
        private List<Cliente> _lista = new List<Cliente>();

        public FrmClientes()
        {
            InitializeComponent();
            Load += FrmClientes_Load;
            mnuVolver.Click += mnuVolver_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            txtBuscar.TextChanged += Filtrar;

            // Limites de los campos
            txtCedula.MaxLength = 11;
            txtNombre.MaxLength = 60;
            txtTelefono.MaxLength = 10;
            txtBuscar.MaxLength = 40;
            txtCedula.KeyPress += SoloNumeros;
            txtTelefono.KeyPress += SoloNumeros;
            txtNombre.KeyPress += SoloLetras;
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            lblEstado.Text = "";
            CargarClientes();
        }

        private void mnuVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Cedula y telefono: solo digitos
        private void SoloNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Nombre: solo letras y espacios
        private void SoloLetras(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void CargarClientes()
        {
            try
            {
                _lista = _servicio.Listar();
                MostrarClientes();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Filtrar(object sender, EventArgs e)
        {
            MostrarClientes();
        }

        // Muestra los clientes en la tabla, filtrando por nombre o cedula (sin importar mayusculas)
        private void MostrarClientes()
        {
            string texto = txtBuscar.Text.Trim();
            List<Cliente> visibles = new List<Cliente>();

            foreach (Cliente cliente in _lista)
            {
                if (texto == "" || cliente.Nombre.ContieneIgnorandoCase(texto) || cliente.Cedula.Contains(texto))
                    visibles.Add(cliente);
            }

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = visibles;

            dgvClientes.Columns["Id"].Visible = false;
            dgvClientes.Columns["Cedula"].HeaderText = "Cédula";
            dgvClientes.Columns["Telefono"].HeaderText = "Teléfono";
            dgvClientes.Columns["Cedula"].FillWeight = 25;
            dgvClientes.Columns["Nombre"].FillWeight = 50;
            dgvClientes.Columns["Telefono"].FillWeight = 25;

            lblTotal.Text = "Mostrando " + visibles.Count + " de " + _lista.Count + " cliente(s)";
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Cliente nuevo = _servicio.Registrar(txtCedula.Text.Trim(), txtNombre.Text, txtTelefono.Text);
                BitacoraServicio.Registrar(Sesion.Actual.NombreUsuario, "CLIENTE_AGREGADO", nuevo.Cedula);

                lblEstado.Text = "Cliente guardado: " + nuevo.Nombre;
                LimpiarCampos();
                CargarClientes();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo guardar en la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            lblEstado.Text = "";
        }

        private void LimpiarCampos()
        {
            txtCedula.Clear();
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCedula.Focus();
        }
    }
}
