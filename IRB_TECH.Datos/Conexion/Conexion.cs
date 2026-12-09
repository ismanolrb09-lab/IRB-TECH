using System.Data.SqlClient;

namespace IRB_TECH.Datos
{
    public static class Conexion
    {
       //conexion a la bdD
        private const string Cadena =@"Server=.\SQLEXPRESS;Database=IRBTech;Trusted_Connection=True;";

        public static SqlConnection Crear()
        {
            return new SqlConnection(Cadena);
        }
    }
}