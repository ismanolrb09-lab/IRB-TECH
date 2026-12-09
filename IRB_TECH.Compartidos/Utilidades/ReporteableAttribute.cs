using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Utilidades
{
    [AttributeUsage(AttributeTargets.Property)]
    public class ReporteableAttribute : Attribute
    {
        public string Titulo { get; }
        public int Orden { get; }

        public ReporteableAttribute(string titulo, int orden)
        {
            Titulo = titulo;
            Orden = orden;
        }
    }
}
