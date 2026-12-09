using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;


namespace IRB_TECH.Modelos
{
    public record Cliente(int Id, string Cedula, string Nombre, string Telefono);

    public record Factura(int VentaId, DateTime Fecha, string NombreCliente,
                          decimal Subtotal, decimal Descuento, decimal Itbis, decimal Total);

    public record GarantiaInfo(string Imei, string Equipo, string NombreCliente, DateTime Vence);
}