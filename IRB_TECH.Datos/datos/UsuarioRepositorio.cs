using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using IRB_TECH.Modelos;

namespace IRB_TECH.Datos
{
    public class UsuarioRepositorio
    {
        // Devuelve el usuario si el nombre y la clave coinciden; si no, devuelve null
        public Usuario Validar(string nombreUsuario, string clave)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Usuario, NombreCompleto FROM Usuarios WHERE Usuario = @usuario AND Clave = @clave", cn);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);
                cmd.Parameters.AddWithValue("@clave", clave);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        Usuario usuario = new Usuario();
                        usuario.Id = rd.GetInt32(0);
                        usuario.NombreUsuario = rd.GetString(1);
                        usuario.NombreCompleto = rd.GetString(2);
                        return usuario;
                    }
                }
            }

            return null;
        }
    }
}