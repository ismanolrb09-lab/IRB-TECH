using System;
using IRB_TECH.Utilidades;

namespace IRB_TECH.Modelos
{
    public abstract class Equipo
    {
        private string _imei;
        private decimal _precio;
        private int _almacenamiento;

        [Reporteable("IMEI", 1)]
        public string Imei
        {
            get { return _imei; } set
            {

                {
                    if (!value.EsImeiValido())
                        throw new ImeiInvalidoException(value);
                    _imei = value;
                }
            }
            [Reporteable("Marca", 2)]
            public string Marca { get; set; }

        [Reporteable("Modelo", 3)]
        public string Modelo { get; set; }

        [Reporteable("Condicion", 4)]
        public abstract Condicion Condicion { get; }

        [Reporteable("Almacenamiento (GB)", 5)]
        public int Almacenamiento
        {
            get { return _almacenamiento; } set
            {
                if (value <= 0) throw new ArgumentException("El almacenamiento debe ser mayor que cero.");
                _almacenamiento = value;
            }
        }
    }
}