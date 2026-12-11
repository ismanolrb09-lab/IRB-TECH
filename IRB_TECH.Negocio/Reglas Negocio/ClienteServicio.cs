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

        // Todos los clientes (para llenar la lista de busqueda)
        public List<Cliente> Listar()
        {
            return _repositorio.ObtenerTodos();
        }

        // Devuelve null si el cliente no existe
        public Cliente BuscarPorCedula(string cedula)
        {
            if (!cedula.TieneSoloDigitos(11))
                throw new ArgumentException("La cédula debe tener 11 dígitos.");

            return _repositorio.ObtenerPorId(cedula);
        }
         public Cliente Registrar(string cedula, string nombre, string telefono)
        {
            if (!cedula.TieneSoloDigitos(11))
                throw new ArgumentException("La cédula debe tener 11 dígitos.");

            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del cliente es obligatorio.");

            if (nombre.Trim().Length > 60)
                throw new ArgumentException("El nombre no puede pasar de 60 caracteres.");

            if (telefono.Trim() != "" && !telefono.Trim().TieneSoloDigitos(10))
                throw new ArgumentException("El teléfono debe tener 10 dígitos.");

            if (_repositorio.ObtenerPorId(cedula) != null)
                throw new ArgumentException("Ya existe un cliente con esa cédula.");

            _repositorio.Agregar(new Cliente(0, cedula, nombre.Trim(), telefono.Trim()));
            return _repositorio.ObtenerPorId(cedula);   // ya con ssu Id
        }
    }
}