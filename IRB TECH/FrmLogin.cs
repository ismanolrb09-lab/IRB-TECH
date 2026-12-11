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

namespace IRB_TECH
{
    public partial class FrmLogin : Form
    {
        private readonly AuthServicio _auth = new AuthServicio();

        public FrmLogin()
        {
            InitializeComponent();
            AcceptButton = btnEntrar;          // Enter = entrar
            txtClave.UseSystemPasswordChar = true;
            lblError.Text = "";
            btnEntrar.Click += btnEntrar_Click;
            btnSalir.Click += btnSalir_Click;
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            try
            {
                Sesion.Actual = _auth.Login(txtUsuario.Text.Trim(), txtClave.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (CredencialesInvalidasException ex)
            {
                lblError.Text = ex.Message;
                txtClave.Clear();
                txtClave.Focus();
            }
            catch (SqlException ex)
            {
                lblError.Text = ex.Message;
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}