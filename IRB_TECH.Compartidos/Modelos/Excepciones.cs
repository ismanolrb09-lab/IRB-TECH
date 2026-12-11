using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace IRB_TECH.Modelos
{
    public class ImeiInvalidoException : Exception
    {
        public string Imei { get; }

        public ImeiInvalidoException(string imei)
            : base("El IMEI '" + imei + "' no es válido. Debe tener 15 dígitos y pasar la verificación.")
        {
            Imei = imei;
        }
    }

    public class EquipoNoDisponibleException : Exception
    {
        public EquipoNoDisponibleException(string imei, EstadoEquipo estado)
            : base("El equipo " + imei + " no se puede vender porque está " + estado + ".")
        {
        }
    }

    public class CredencialesInvalidasException : Exception
    {
        public CredencialesInvalidasException()
            : base("Usuario o contraseña incorrectos.")
        {
        }
    }

    public class UsuarioBloqueadoException : Exception
    {
        public UsuarioBloqueadoException()
            : base("Usuario bloqueado por intentos fallidos o inactivo.")
        {
        }
    }
    public class VentaInvalidaException : Exception
    {
        public VentaInvalidaException(string mensaje) : base(mensaje)
        {
        }
    }
}

