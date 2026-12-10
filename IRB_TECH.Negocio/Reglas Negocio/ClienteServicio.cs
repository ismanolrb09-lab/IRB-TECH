using IRB_TECH.Datos;
using IRB_TECH.Modelos;
using IRB_TECH.Utilidades;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Negocio
{
    public class ClienteServicio
    {
        private readonly ClienteRepositorio _repositorio = new ClienteRepositorio();

        // Devuelve null si el cliente no existe
        public Cliente BuscarPorCedula(string cedula)
        {
            if (!cedula.TieneSoloDigitos(11))
                throw new ArgumentException("La cédula debe tener 11 dígitos.");

            return _repositorio.ObtenerPorId(cedula);
        }
    }
}