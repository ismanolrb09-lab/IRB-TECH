using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IRB_TECH.Datos;
using IRB_TECH.Modelos;

namespace IRB_TECH.Negocio
{
    public static class Sesion
    {
        public static Usuario Actual { get; set; }
    }

    public class AuthServicio
    {
        private readonly UsuarioRepositorio _repositorio = new UsuarioRepositorio();

        public Usuario Login(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(clave))
                throw new CredencialesInvalidasException();

            Usuario usuario = _repositorio.Validar(nombreUsuario, clave);

            if (usuario == null)
            {
                BitacoraServicio.Registrar(nombreUsuario, "LOGIN_FALLIDO");
                throw new CredencialesInvalidasException();
            }

            BitacoraServicio.Registrar(nombreUsuario, "LOGIN_OK");
            return usuario;
        }
    }
}