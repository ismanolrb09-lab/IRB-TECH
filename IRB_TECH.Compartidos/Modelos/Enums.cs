using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Modelos
{
    public enum Condicion
    {
        Nuevo = 0,
        Usado = 1
    }

    public enum EstadoEquipo
    {
        Disponible = 0,
        Vendido = 1,
        EnGarantia = 2,
        Devuelto = 3
    }

    public enum TipoPago
    {
        Contado = 0,
        Tarjeta = 1,
        Financiado = 2
    }
}