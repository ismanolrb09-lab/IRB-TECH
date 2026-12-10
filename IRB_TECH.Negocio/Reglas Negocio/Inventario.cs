using IRB_TECH.Modelos;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Negocio
{
    public class Inventario : IEnumerable<Equipo>
    {
        private List<Equipo> _equipos = new List<Equipo>();

        public int Cantidad
        {
            get { return _equipos.Count; }
        }

        public void Cargar(List<Equipo> equipos)
        {
            _equipos = equipos;
        }

        public void Agregar(Equipo equipo)
        {
            _equipos.Add(equipo);
        }

        public Equipo BuscarPorImei(string imei)
        {
            foreach (Equipo equipo in _equipos)
            {
                if (equipo.Imei == imei)
                    return equipo;
            }
            return null;
        }
        // Filtra con un delegado (Predicate) el criterio lo decide quien llama
        public List<Equipo> Filtrar(Predicate<Equipo> criterio)
        {
            List<Equipo> resultado = new List<Equipo>();

            foreach (Equipo equipo in _equipos)
            {
                if (criterio(equipo))        // pregunta al delegado si este equipo cumple
                    resultado.Add(equipo);
            }

            return resultado;
        }

        // Ordenado por precio (usa IComparable de Equipo)
        public List<Equipo> Ordenados()
        {
            List<Equipo> copia = new List<Equipo>(_equipos);
            copia.Sort();
            return copia;
        }

        public IEnumerator<Equipo> GetEnumerator()
        {
            return _equipos.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}