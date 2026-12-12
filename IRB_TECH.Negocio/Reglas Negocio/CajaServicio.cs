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
        private readonly EquipoRepositorio _equipos = new EquipoRepositorio();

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
        public void CalcularTotales(List<Equipo> equipos, TipoPago pago,
                                          out decimal subtotal, out decimal descuento,
                                          out decimal itbis, out decimal total)
        {
            subtotal = 0;
            foreach (Equipo equipo in equipos)
            {
                subtotal += equipo.Precio;
            }

            descuento = Math.Round(subtotal * PorcentajeDescuento(pago, equipos.Count), 2);
            itbis = Math.Round((subtotal - descuento) * TasaItbis, 2);
            total = subtotal - descuento + itbis;
        }

        public Factura Vender(Cliente cliente, List<Equipo> equipos, TipoPago pago)
        {
            if (cliente == null)
                throw new VentaInvalidaException("Debes seleccionar un cliente de la lista.");

            if (equipos == null || equipos.Count == 0)
                throw new VentaInvalidaException("La venta debe tener al menos un equipo.");

            foreach (Equipo equipo in equipos)
            {
                if (equipo.Estado != EstadoEquipo.Disponible)
                    throw new EquipoNoDisponibleException(equipo.Imei, equipo.Estado);

                // Se vuelve a consultar la base: otro usuario pudo haber vendido o eliminado el equipo
                Equipo actual = _equipos.ObtenerPorId(equipo.Imei);
                if (actual == null)
                    throw new VentaInvalidaException("El equipo " + equipo.Imei + " ya no existe en el inventario.");
                if (actual.Estado != EstadoEquipo.Disponible)
                    throw new EquipoNoDisponibleException(actual.Imei, actual.Estado);
            }

            decimal subtotal, descuento, itbis, total;
            CalcularTotales(equipos, pago, out subtotal, out descuento, out itbis, out total);

            DateTime fecha = DateTime.Now;

            // Primero se guarda la venta (aun sin numero de factura)
            Factura borrador = new Factura(0, fecha, cliente.Nombre, subtotal, descuento, itbis, total);
            int ventaId = _ventas.GuardarVenta(cliente.Id, pago, borrador);

            // Luego a cada equipo> su detalle y su estado
            foreach (Equipo equipo in equipos)
            {
                _ventas.GuardarDetalle(ventaId, equipo, fecha);
                _ventas.MarcarVendido(equipo.Imei);
                equipo.Estado = EstadoEquipo.Vendido;
            }

            Factura factura = new Factura(ventaId, fecha, cliente.Nombre, subtotal, descuento, itbis, total);

            // Avisa a todos los suscriptores
            if (VentaRegistrada != null)
                VentaRegistrada(this, new VentaRegistradaEventArgs(factura, equipos.Count));

            return factura;
        }
        public List<Factura> ObtenerFacturas()
        {
            return _ventas.ObtenerFacturas();
        }

        public List<GarantiaInfo> ObtenerGarantias()
        {
            return _ventas.ObtenerGarantias();
        }
    }
}