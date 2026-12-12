using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using IRB_TECH.Modelos;
using IRB_TECH.Negocio;

namespace IRB_TECH
{
    public partial class FrmEquipos : Form
    {
        private readonly InventarioServicio _servicio = new InventarioServicio();

        public FrmEquipos()
        {
            InitializeComponent();
            Load += FrmEquipos_Load;
            mnuVolver.Click += mnuVolver_Click;
            btnAgregar.Click += btnAgregar_Click;
            btnOrdenar.Click += btnOrdenar_Click;
            btnEliminar.Click += btnEliminar_Click;
            txtBuscar.TextChanged += Filtrar;
            cboEstado.SelectedIndexChanged += Filtrar;

            // Limites de los campos
            txtImei.MaxLength = 15;
            txtMarca.MaxLength = 30;
            txtModelo.MaxLength = 40;
            txtPrecio.MaxLength = 10;
            txtBuscar.MaxLength = 40;
            txtImei.KeyPress += SoloNumeros;
            txtMarca.KeyPress += SoloLetras;
            txtModelo.KeyPress += LetrasYNumeros;
            txtPrecio.KeyPress += SoloPrecio;
        }

        // IMEI: solo digitos
        private void SoloNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        // Marca: solo letras y espacios
        private void SoloLetras(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        // Modelo: letras, numeros, espacio y guion (ej: "Galaxy S21", "Note 12-Pro")
        private void LetrasYNumeros(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetterOrDigit(e.KeyChar)
                && e.KeyChar != ' ' && e.KeyChar != '-')
                e.Handled = true;
        }

        // Precio: digitos y un solo punto o coma decimal
        private void SoloPrecio(object sender, KeyPressEventArgs e)
        {
            TextBox caja = (TextBox)sender;

            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar))
                return;

            bool esSeparador = e.KeyChar == '.' || e.KeyChar == ',';
            if (esSeparador && !caja.Text.Contains(".") && !caja.Text.Contains(","))
                return;

            e.Handled = true;
        }

        private void FrmEquipos_Load(object sender, EventArgs e)
        {
            cboCondicion.Items.Add("Nuevo");
            cboCondicion.Items.Add("Usado");
            cboCondicion.SelectedIndex = 0;

            cboEstado.Items.Add("Todos");
            foreach (string nombre in Enum.GetNames(typeof(EstadoEquipo)))
            {
                cboEstado.Items.Add(nombre);
            }
            cboEstado.SelectedIndex = 0;

            try
            {
                _servicio.Cargar();
                AplicarFiltros();
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo conectar con la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mnuVolver_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Filtrar(object sender, EventArgs e)
        {
            AplicarFiltros();
        }

        private void AplicarFiltros()
        {
            List<Equipo> lista = _servicio.Buscar(txtBuscar.Text.Trim());

            if (cboEstado.SelectedIndex > 0)
            {
                EstadoEquipo estado = (EstadoEquipo)Enum.Parse(typeof(EstadoEquipo), cboEstado.Text);
                lista = lista.FindAll(eq => eq.Estado == estado);   // lambda como filtro
            }

            MostrarEnGrid(lista);
        }

        private void MostrarEnGrid(List<Equipo> lista)
        {
            dgvEquipos.DataSource = null;
            dgvEquipos.DataSource = lista;

            if (dgvEquipos.Columns["Precio"] != null)
                dgvEquipos.Columns["Precio"].DefaultCellStyle.Format = "N2";

            if (dgvEquipos.Columns["Imei"] != null)
                dgvEquipos.Columns["Imei"].HeaderText = "IMEI";
            if (dgvEquipos.Columns["Condicion"] != null)
                dgvEquipos.Columns["Condicion"].HeaderText = "Condición";
            if (dgvEquipos.Columns["Almacenamiento"] != null)
                dgvEquipos.Columns["Almacenamiento"].HeaderText = "GB";
            if (dgvEquipos.Columns["MesesGarantia"] != null)
                dgvEquipos.Columns["MesesGarantia"].HeaderText = "Garantía (meses)";

            lblTotal.Text = "Mostrando " + lista.Count + " equipo(s)";
        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            MostrarEnGrid(_servicio.Ordenados());
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvEquipos.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un equipo de la tabla.", "Eliminar",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            Equipo seleccionado = dgvEquipos.CurrentRow.DataBoundItem as Equipo;
            if (seleccionado == null)
                return;

            DialogResult respuesta = MessageBox.Show("¿Eliminar " + seleccionado + "?", "Confirmar",
                                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                _servicio.EliminarEquipo(seleccionado.Imei);
                BitacoraServicio.Registrar(Sesion.Actual.NombreUsuario, "EQUIPO_ELIMINADO", seleccionado.Imei);

                AplicarFiltros();
                MessageBox.Show("Equipo eliminado.", "Listo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "No se puede eliminar", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (SqlException)
            {
                MessageBox.Show("No se pudo eliminar en la base de datos.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                // Se acepta punto o coma como decimal; se cambia la coma por punto para que "10,5" no se lea como 105
                decimal precio;
                string textoPrecio = txtPrecio.Text.Trim().Replace(',', '.');
                if (!decimal.TryParse(textoPrecio, System.Globalization.NumberStyles.AllowDecimalPoint,
                                      System.Globalization.CultureInfo.InvariantCulture, out precio))
                {
                    MessageBox.Show("El precio debe ser un número.", "Dato inválido",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Condicion condicion = cboCondicion.SelectedIndex == 0 ? Condicion.Nuevo : Condicion.Usado;

                _servicio.AgregarEquipo(txtImei.Text.Trim(), txtMarca.Text, txtModelo.Text,
                                        condicion, (int)nudAlmacenamiento.Value, precio);

                BitacoraServicio.Registrar(Sesion.Actual.NombreUsuario, "EQUIPO_AGREGADO", txtImei.Text.Trim());

                LimpiarCampos();
                AplicarFiltros();
                MessageBox.Show("Equipo agregado correctamente.", "Listo",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (ImeiInvalidoException ex)
            {
                MessageBox.Show(ex.Message, "IMEI inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        private void LimpiarCampos()
        {
            txtImei.Clear();
            txtMarca.Clear();
            txtModelo.Clear();
            txtPrecio.Clear();
            nudAlmacenamiento.Value = 128;
            cboCondicion.SelectedIndex = 0;
            txtImei.Focus();
        }
    }
}