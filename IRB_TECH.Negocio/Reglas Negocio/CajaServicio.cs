using System;
using System.Collections.Generic;

using System.Text;
using System.Threading.Tasks;
using IRB_TECH.Datos;
using IRB_TECH.Modelos;

namespace IRB_TECH.Negocio
{
    public class CajaServicio
    {
        public const decimal TasaItbis = 0.18m;

        private readonly VentaRepositorio _ventas = new VentaRepositorio();

        // Evento propio: se dispara cada vez que se registra una venta
        public event EventHandler<VentaRegistradaEventArgs> VentaRegistrada;

        // Expresión switch con patrones
        public decimal PorcentajeDescuento(TipoPago pago, int cantidad)
        {
            // 5% si paga de contado
            decimal porPago = pago switch
            {
                TipoPago.Contado => 0.05m,
                _ => 0m
            };

            // 10% extra si compra 2 o más equipos
            decimal porCantidad = cantidad switch
            {
                >= 2 => 0.10m,
                _ => 0m
            };

            return porPago + porCantidad;
        }
        //switch
        public string DescribirPago(TipoPago pago)
        {
            switch (pago)
            {
                case TipoPago.Contado:
                    return "Pago de contado";
                case TipoPago.Tarjeta:
                    return "Pago con tarjeta";
                case TipoPago.Financiado:
                    return "Pago financiado";
                default:
                    return "Desconocido";
            }
        }
    }
}