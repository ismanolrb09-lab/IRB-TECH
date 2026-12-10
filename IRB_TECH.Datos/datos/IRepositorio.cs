using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IRB_TECH.Modelos;

namespace IRB_TECH.Datos
{
    public interface IRepositorio<T>
    {
        List<T> ObtenerTodos();
        T ObtenerPorId(string id);
        void Agregar(T entidad);
        void Actualizar(T entidad);
    }
}