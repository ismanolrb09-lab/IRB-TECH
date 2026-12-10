using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace IRB_TECH.Datos
{
    public class BitacoraRepositorio
    {
        public void Registrar(string usuario, string accion, string detalle)
        {
            try
            {
             using (SqlConnection cn = Conexion.Crear())
            {
             cn.Open();
           SqlCommand cmd = new SqlCommand(
          "INSERT INTO Bitacora (Usuario, Accion, Detalle) VALUES (@usuario, @accion, @detalle)", cn);
          cmd.Parameters.AddWithValue("@usuario", (object)usuario ?? DBNull.Value);
          cmd.Parameters.AddWithValue("@accion", accion);
          cmd.Parameters.AddWithValue("@detalle", (object)detalle ?? DBNull.Value);
          cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException)
            {
                // Si falla la bitácora, el programa NOoo debe cerrarse
            }
        }
    }
}