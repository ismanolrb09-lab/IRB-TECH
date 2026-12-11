using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Reflection;
using IRB_TECH.Modelos;
using IRB_TECH.Utilidades;

namespace IRB_TECH.Negocio
{
    public class ReporteServicio
    {
        //Reflection/ lee el atributo [Reporteable] de las propiedades de Equipo
        private ReporteableAttribute LeerAtributo(PropertyInfo propiedad)
        {
            object[] atributos = propiedad.GetCustomAttributes(typeof(ReporteableAttribute), true);
            if (atributos.Length == 0)
                return null;
            return (ReporteableAttribute)atributos[0];
        }

        private List<PropertyInfo> ObtenerColumnas()
        {
            List<PropertyInfo> columnas = new List<PropertyInfo>();

            foreach (PropertyInfo propiedad in typeof(Equipo).GetProperties())
            {
                if (LeerAtributo(propiedad) != null)
                    columnas.Add(propiedad);
            }

            columnas.Sort((a, b) => LeerAtributo(a).Orden.CompareTo(LeerAtributo(b).Orden));
            return columnas;
        }

        public string Encabezado()
        {
            List<string> titulos = new List<string>();
            foreach (PropertyInfo propiedad in ObtenerColumnas())
            {
                titulos.Add(LeerAtributo(propiedad).Titulo);
            }
            return string.Join(" | ", titulos);
        }

        public string LineaEquipo(Equipo equipo)
        {
            List<string> valores = new List<string>();

            foreach (PropertyInfo propiedad in ObtenerColumnas())
            {
                object valor = propiedad.GetValue(equipo, null);

                if (valor is decimal)
                    valores.Add(((decimal)valor).ToDinero());
                else
                    valores.Add(valor == null ? "" : valor.ToString());
            }

            return string.Join(" | ", valores);
        }

        // Reportes con StringBuilder
        public string ReporteInventario(List<Equipo> equipos)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("REPORTE DE INVENTARIO");
            sb.AppendLine(Encabezado());

            decimal total = 0;
            foreach (Equipo equipo in equipos)
            {
                sb.AppendLine(LineaEquipo(equipo));
                total += equipo.Precio;
            }

            sb.AppendLine("Cantidad de equipos: " + equipos.Count);
            sb.AppendLine("Valor total: " + total.ToDinero());
            return sb.ToString();
        }

        public string ReporteVentas(List<Factura> facturas)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("REPORTE DE VENTAS");

            decimal totalVendido = 0;
            foreach (Factura f in facturas)
            {
                sb.AppendLine("Factura #" + f.VentaId + " - " + f.Fecha.ToString("dd/MM/yyyy") +
                              " - " + f.NombreCliente + " - " + f.Total.ToDinero());
                totalVendido += f.Total;
            }

            sb.AppendLine("Ventas realizadas: " + facturas.Count);
            sb.AppendLine("Total vendido: " + totalVendido.ToDinero());
            return sb.ToString();
        }

        public string ReporteGarantias(List<GarantiaInfo> garantias)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("REPORTE DE GARANTIAS");

            foreach (GarantiaInfo g in garantias)
            {
                string estado;
                if (DateTime.Today <= g.Vence)
                    estado = "VIGENTE";
                else
                    estado = "VENCIDA";

                sb.AppendLine(g.Equipo + " (" + g.Imei + ") - " + g.NombreCliente +
                              " - vence " + g.Vence.ToString("dd/MM/yyyy") + " - " + estado);
            }

            return sb.ToString();
        }
    }
}