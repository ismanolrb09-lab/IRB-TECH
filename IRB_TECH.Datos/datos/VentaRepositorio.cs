using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using IRB_TECH.Modelos;

namespace IRB_TECH.Datos
{
    public class VentaRepositorio
    {
        // Guarda la venta y devuelve el número de factura
        public int GuardarVenta(int clienteId, TipoPago pago, Factura factura)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                string sql = "INSERT INTO Ventas (ClienteId, Fecha, TipoPago, Subtotal, Descuento, Itbis, Total) " +
                             "VALUES (@cliente, @fecha, @pago, @subtotal, @descuento, @itbis, @total); " +
                             "SELECT CAST(SCOPE_IDENTITY() AS INT);";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@cliente", clienteId);
                cmd.Parameters.AddWithValue("@fecha", factura.Fecha);
                cmd.Parameters.AddWithValue("@pago", (byte)pago);
                cmd.Parameters.AddWithValue("@subtotal", factura.Subtotal);
                cmd.Parameters.AddWithValue("@descuento", factura.Descuento);
                cmd.Parameters.AddWithValue("@itbis", factura.Itbis);
                cmd.Parameters.AddWithValue("@total", factura.Total);
                return (int)cmd.ExecuteScalar();
            }
        }
        // Guarda un equipo vendido con la fecha en que vence su garantía
        public void GuardarDetalle(int ventaId, Equipo equipo, DateTime fecha)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                string sql = "INSERT INTO VentaDetalle (VentaId, Imei, PrecioVenta, GarantiaHasta) " +
                             "VALUES (@venta, @imei, @precio, @garantia)";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@venta", ventaId);
                cmd.Parameters.AddWithValue("@imei", equipo.Imei);
                cmd.Parameters.AddWithValue("@precio", equipo.Precio);
                cmd.Parameters.AddWithValue("@garantia", equipo.CalcularVencimiento(fecha).Date);
                cmd.ExecuteNonQuery();
            }
        }

        // Cambia el estado del equipo a Vendido
        public void MarcarVendido(string imei)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Equipos SET Estado = @estado WHERE Imei = @imei", cn);
                cmd.Parameters.AddWithValue("@estado", (byte)EstadoEquipo.Vendido);
                cmd.Parameters.AddWithValue("@imei", imei);
                cmd.ExecuteNonQuery();
            }
        }
        public List<Factura> ObtenerFacturas()
        {
            List<Factura> lista = new List<Factura>();

            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                string sql = "SELECT v.Id, v.Fecha, c.Nombre, v.Subtotal, v.Descuento, v.Itbis, v.Total " +
                             "FROM Ventas v INNER JOIN Clientes c ON c.Id = v.ClienteId " +
                             "ORDER BY v.Fecha DESC";
                SqlCommand cmd = new SqlCommand(sql, cn);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new Factura(rd.GetInt32(0), rd.GetDateTime(1), rd.GetString(2),
                                              rd.GetDecimal(3), rd.GetDecimal(4), rd.GetDecimal(5), rd.GetDecimal(6)));
                    }
                }
            }

            return lista;
        }

        public List<GarantiaInfo> ObtenerGarantias()
        {
            List<GarantiaInfo> lista = new List<GarantiaInfo>();

            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                string sql = "SELECT d.Imei, e.Marca + ' ' + e.Modelo, c.Nombre, d.GarantiaHasta " +
               "FROM VentaDetalle d " +
                 "INNER JOIN Equipos e ON e.Imei = d.Imei " +
                "INNER JOIN Ventas v ON v.Id = d.VentaId " +
               "INNER JOIN Clientes c ON c.Id = v.ClienteId " +
               "ORDER BY d.GarantiaHasta";
                SqlCommand cmd = new SqlCommand(sql, cn);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                     lista.Add(new GarantiaInfo(rd.GetString(0), rd.GetString(1), rd.GetString(2), rd.GetDateTime(3)));
                    }
                }
            }

            return lista;
        }
    }
}