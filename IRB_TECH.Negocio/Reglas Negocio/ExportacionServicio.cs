using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Threading;
using IRB_TECH.Modelos;

namespace IRB_TECH.Negocio
{
    public class ExportacionServicio
    {
        public async Task ExportarInventarioAsync(string ruta, List<Equipo> equipos, IProgress<int> progreso)
        {
            ReporteServicio reporte = new ReporteServicio();
            StringBuilder texto = new StringBuilder();

            texto.AppendLine(reporte.Encabezado());

            for (int i = 0; i < equipos.Count; i++)
            {
                texto.AppendLine(reporte.LineaEquipo(equipos[i]));
                await Task.Delay(300);   // simulara lo q es una operación larga para ver la barra

                if (progreso != null)
                    progreso.Report((i + 1) * 100 / equipos.Count);
            }

            File.WriteAllText(ruta, texto.ToString());   //guarda el archivo de una ve
        }
    }
}