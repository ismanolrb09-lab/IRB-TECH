using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Utilidades
{
    public static class Extensiones
    {
        // Dinero en formato dominicano (es-DO): RD$ 1,234.50
        public static string ToDinero(this decimal valor)
        {
            return "RD$ " + valor.ToString("N2", new System.Globalization.CultureInfo("es-DO"));
        }
        //2) True si el texto tiene exactamente lo q es "cantidad" dígitos
        public static bool TieneSoloDigitos(this string texto, int cantidad)
        {
            if (string.IsNullOrWhiteSpace(texto) || texto.Length != cantidad)
                return false;

            foreach (char c in texto)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        //3) El IMEI tiene 15 dígitos
        public static bool EsImeiValido(this string imei)
        {
            return imei.TieneSoloDigitos(15);
        }

        //4) Búsqueda sin importar mayúsculas
        public static bool ContieneIgnorandoCase(this string texto, string buscado)
        {
            if (texto == null || buscado == null)
                return false;

            return texto.ToLower().Contains(buscado.ToLower());
        }
    }
}