using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace IRB_TECH
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // Red de seguridad: si algo inesperado falla, se muestra un mensaje y el programa sigue abierto
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
                MessageBox.Show("Ocurrió un error inesperado: " + e.Exception.Message, "IRB TECH",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new FrmPrincipal());
        }
    }
}