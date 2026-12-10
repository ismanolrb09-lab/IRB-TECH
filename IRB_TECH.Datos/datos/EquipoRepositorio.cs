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
