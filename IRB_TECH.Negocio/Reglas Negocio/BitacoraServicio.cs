using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IRB_TECH.Datos;

namespace IRB_TECH.Negocio
{
    public static class BitacoraServicio
    {
        public static void Registrar(string usuario, string accion, string detalle = null)
        {
            new BitacoraRepositorio().Registrar(usuario, accion, detalle);
        }
    }
}