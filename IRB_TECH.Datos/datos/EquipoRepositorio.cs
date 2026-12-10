using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using IRB_TECH.Modelos;


namespace IRB_TECH.Datos
{
    public class EquipoRepositorio : IRepositorio<Equipo>
    {
        private const string Consulta =
            "SELECT Imei, Marca, Modelo, Condicion, Almacenamiento, Precio, Estado FROM Equipos";
        public List<Equipo> ObtenerTodos()
        {
        List<Equipo> lista = new List<Equipo>();

        using (SqlConnection cn = Conexion.Crear())
            {
         cn.Open();
          SqlCommand cmd = new SqlCommand(Consulta, cn);

          using (SqlDataReader rd = cmd.ExecuteReader())
                {
            while (rd.Read())
             {
              lista.Add(LeerEquipo(rd));
            }
          }
          public Equipo ObtenerPorId(string imei)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand(Consulta + " WHERE Imei = @imei", cn);
                cmd.Parameters.AddWithValue("@imei", imei);

                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                        return LeerEquipo(rd);
                }
            }

            return null;
        }

        public void Agregar(Equipo equipo)
        {
            using (SqlConnection cn = Conexion.Crear())
            {
                cn.Open();
                string sql = "INSERT INTO Equipos (Imei, Marca, Modelo, Condicion, Almacenamiento, Precio, Estado) " +
                             "VALUES (@imei, @marca, @modelo, @condicion, @almacenamiento, @precio, @estado)";
                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@imei", equipo.Imei);
                cmd.Parameters.AddWithValue("@marca", equipo.Marca);
                cmd.Parameters.AddWithValue("@modelo", equipo.Modelo);
                cmd.Parameters.AddWithValue("@condicion", (byte)equipo.Condicion);
                cmd.Parameters.AddWithValue("@almacenamiento", equipo.Almacenamiento);
                cmd.Parameters.AddWithValue("@precio", equipo.Precio);
                cmd.Parameters.AddWithValue("@estado", (byte)equipo.Estado);
                cmd.ExecuteNonQuery();
            }
        }