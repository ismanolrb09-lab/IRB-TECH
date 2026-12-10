using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IRB_TECH.Datos;
using IRB_TECH.Modelos;
using IRB_TECH.Utilidades;

namespace IRB_TECH.Negocio
{
    public class InventarioServicio
    {
        private readonly EquipoRepositorio _repositorio = new EquipoRepositorio();
        private readonly Inventario _inventario = new Inventario();

        public Inventario Inventario
        {
            get { return _inventario; }
        }

        public void Cargar()
        {
            _inventario.Cargar(_repositorio.ObtenerTodos());
        }

        public void AgregarEquipo(string imei, string marca, string modelo,
                                  Condicion condicion, int almacenamiento, decimal precio)
        {
            if (string.IsNullOrWhiteSpace(marca) || string.IsNullOrWhiteSpace(modelo))
                throw new ArgumentException("La marca y el modelo son obligatorios.");

            Equipo equipo;
            if (condicion == Condicion.Nuevo)
                equipo = new CelularNuevo();
            else
                equipo = new CelularUsado();

            equipo.Imei = imei;                 // lanza ImeiInvalidoException si no es válido
            equipo.Marca = marca.Trim();
            equipo.Modelo = modelo.Trim();
            equipo.Almacenamiento = almacenamiento;
            equipo.Precio = precio;             // lanza ArgumentException si es <= 0

        }
    }
}