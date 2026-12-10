using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using IRB_TECH.Modelos;

namespace IRB_TECH.Datos
{
    public class ClienteRepositorio : IRepositorio<Cliente>
    {
        private const string Consulta = "SELECT Id, Cedula, Nombre, Telefono FROM Clientes";

        public List<Cliente> ObtenerTodos()
        {
            List<Cliente> lista = new List<Cliente>();

            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(Consulta, cn);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(LeerCliente(rd));
                    }
                }
            }

            return lista;
        }
        // El "id" aquí es la cédula
        public Cliente ObtenerPorId(string cedula)
        {
            foreach (Cliente cliente in ObtenerTodos())
            {
                if (cliente.Cedula == cedula)
                    return cliente;
            }

            return null;   // no se encontró, mas facil asi
        }

        public void Agregar(Cliente cliente)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                "INSERT INTO Clientes (Cedula, Nombre, Telefono) VALUES (@cedula, @nombre, @telefono)", cn);
                cmd.Parameters.AddWithValue("@cedula", cliente.Cedula);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        public void Actualizar(Cliente cliente)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(
                "UPDATE Clientes SET Nombre = @nombre, Telefono = @telefono WHERE Cedula = @cedula", cn);
                cmd.Parameters.AddWithValue("@cedula", cliente.Cedula);
                cmd.Parameters.AddWithValue("@nombre", cliente.Nombre);
                cmd.Parameters.AddWithValue("@telefono", cliente.Telefono);
                cmd.ExecuteNonQuery();
            }
        }

        private Cliente LeerCliente(SqlDataReader rd)
        {
            string telefono = rd.IsDBNull(3) ? "" : rd.GetString(3);
            return new Cliente(rd.GetInt32(0), rd.GetString(1), rd.GetString(2), telefono);
        }
    }
}
