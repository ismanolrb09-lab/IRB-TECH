using System;
using IRB_TECH.Utilidades;

namespace IRB_TECH.Modelos
{
    public abstract class Equipo : IComparable<Equipo>, IGarantizable
    {
        private string _imei;
        private decimal _precio;
        private int _almacenamiento;

        [Reporteable("IMEI", 1)]
        public string Imei
        {
            get { return _imei; } set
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

        [Reporteable("Precio", 6)]
        public decimal Precio
        {
            get { return _precio; }
            set
            {
                if (value <= 0)
                throw new ArgumentException("El precio debe ser mayor que cero.");
                _precio = value;
            }
        }

        [Reporteable("Estado", 7)]
        public EstadoEquipo Estado { get; set; } = EstadoEquipo.Disponible;

        public abstract int MesesGarantia { get; }

        public DateTime CalcularVencimiento(DateTime fechaVenta)
        {
            return fechaVenta.AddMonths(MesesGarantia);
        }

        // // IComparable: comparara dos equipos por precio, ero List.Sort() lo usara para ordenar de menor a mayor.
        public int CompareTo(Equipo otro)
        {
            if (otro == null) return 1;
            return Precio.CompareTo(otro.Precio);
        }

        public override string ToString()
        {
            return Marca + " " + Modelo + " (" + Imei + ") - " + Precio.ToDinero();
        }
    }

    public class CelularNuevo : Equipo
    {
        public override Condicion Condicion
        {
            get { return Condicion.Nuevo; }
        }

        public override int MesesGarantia
        {
            get { return 6; }
        }
    }

    public class CelularUsado : Equipo
    {
        public override Condicion Condicion
        {
            get { return Condicion.Usado; }
        }

        public override int MesesGarantia
        {
            get { return 3; }
        }
    }
}