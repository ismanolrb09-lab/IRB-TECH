using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Modelos
{
    public class VentaRegistradaEventArgs : EventArgs
    {
        public Factura Factura { get; }
        public int Cantidad { get; }

        public VentaRegistradaEventArgs(Factura factura, int cantidad)
        {
            Factura = factura;
            Cantidad = cantidad;
        }
    }
}