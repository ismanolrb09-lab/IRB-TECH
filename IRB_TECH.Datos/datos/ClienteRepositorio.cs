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
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(Consulta + " WHERE Cedula = @cedula", cn);
                cmd.Parameters.AddWithValue("@cedula", cedula);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                        return LeerCliente(rd);
                }
            }

            return null;
        }
