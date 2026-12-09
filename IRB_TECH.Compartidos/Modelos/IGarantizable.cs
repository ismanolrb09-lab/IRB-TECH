using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace IRB_TECH.Modelos
{
    public interface IGarantizable
    {
        int MesesGarantia { get; }
        DateTime CalcularVencimiento(DateTime fechaVenta);
    }
}
