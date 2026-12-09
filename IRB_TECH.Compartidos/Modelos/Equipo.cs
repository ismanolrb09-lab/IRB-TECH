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
                