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
        public Usuario ObtenerPorNombre(string nombreUsuario)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                    "SELECT Id, Usuario, NombreCompleto, Activo, Intentos FROM Usuarios WHERE Usuario = @usuario", cn);
                cmd.Parameters.AddWithValue("@usuario", nombreUsuario);