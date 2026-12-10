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