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

            if (_inventario.BuscarPorImei(imei) != null)
                throw new ArgumentException("Ya existe un equipo con ese IMEI.");

            _repositorio.Agregar(equipo);
            _inventario.Agregar(equipo);
        }

        // Busqueda por IMEI, marca o modelo (sin importar mayúsculas)
        public List<Equipo> Buscar(string texto)
        {
            return _inventario.Filtrar(eq =>
                eq.Imei.ContieneIgnorandoCase(texto) ||
                eq.Marca.ContieneIgnorandoCase(texto) ||
                eq.Modelo.ContieneIgnorandoCase(texto));
        }

        public List<Equipo> Disponibles()
        {
            return _inventario.Filtrar(eq => eq.Estado == EstadoEquipo.Disponible);
        }

        public List<Equipo> ObtenerTodos()
        {
            return new List<Equipo>(_inventario);
        }

        public List<Equipo> Ordenados()
        {
            return _inventario.Ordenados();
        }

        // Ciclo sobre la lista
        public decimal ValorDisponible()
        {
            decimal total = 0;
            foreach (Equipo equipo in _inventario)
            {
                if (equipo.Estado == EstadoEquipo.Disponible)
                    total += equipo.Precio;
            }
            return total;
        }

        public void EliminarEquipo(string imei)
        {
            Equipo equipo = _inventario.BuscarPorImei(imei);

            if (equipo == null)
                throw new ArgumentException("El equipo no existe.");

            if (equipo.Estado != EstadoEquipo.Disponible)
                throw new ArgumentException("Solo se pueden eliminar equipos disponibles.");

            _repositorio.Eliminar(imei);
            Cargar();   // vuelve a leer el inventario desde la base de datos
        }

        // Dictionary= cantidad de equipos por marca
        public Dictionary<string, int> ResumenPorMarca()
        {
            Dictionary<string, int> resumen = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (Equipo equipo in _inventario)
            {
                if (resumen.ContainsKey(equipo.Marca))
                    resumen[equipo.Marca]++;
                else
                    resumen[equipo.Marca] = 1;
            }

            return resumen;
        }
    }
}