using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorInvernadero
{
    public class Invernadero
    {
        private string _nombreSector;
        private int _temperaturaActual;
        private int _humedadSuelo;
        private bool _sistemaRiegoActivo;
        private bool _calefaccionActiva;
        private string _tipoCultivo;

        public Invernadero(string nombreSector, string tipoCultivo)
        {
            NombreSector = nombreSector;
            TipoCultivo = tipoCultivo;

            TemperaturaActual = 25;
            HumedadSuelo = 50;

            SistemaRiegoActivo = false;
            CalefaccionActiva = false;
        }

        public string NombreSector
        {
            get { return _nombreSector; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _nombreSector = value;
                }
                else
                {
                    _nombreSector = "GENERAL";
                }
            }
        }

        public int TemperaturaActual
        {
            get { return _temperaturaActual; }
            set { _temperaturaActual = value; }
        }

        public int HumedadSuelo
        {
            get { return _humedadSuelo; }
            set
            {
                if (value < 0)
                {
                    _humedadSuelo = 0;
                }
                else if (value > 100)
                {
                    _humedadSuelo = 100;
                }
                else
                {
                    _humedadSuelo = value;
                }
            }
        }

        public bool SistemaRiegoActivo
        {
            get { return _sistemaRiegoActivo; }
            set
            {
                if (HumedadSuelo >= 100 && value == true)
                {
                    _sistemaRiegoActivo = false;
                    return;
                }
                _sistemaRiegoActivo = value;
            }
        }

        public bool CalefaccionActiva
        {
            get { return _calefaccionActiva; }
            set
            {
                if (TemperaturaActual > 45 && value == true)
                {
                    _calefaccionActiva = false;
                    return;
                }
                _calefaccionActiva = value;
            }
        }

        public string TipoCultivo
        {
            get { return _tipoCultivo; }
            set
            {
                if (value.ToUpper() == "TROPICAL" || value.ToUpper() == "DESERTICO")
                {
                    _tipoCultivo = value.ToUpper();
                }
                else
                {
                    _tipoCultivo = "TROPICAL";
                }
            }
        }
        public string ReporteEstado
        {
            get
            {
                string alerta = "PARAMETROS OK";

                if (TipoCultivo == "TROPICAL")
                {
                    if (HumedadSuelo < 60)
                    {
                        alerta = "BAJA HUMEDAD";
                    }
                    else if (TemperaturaActual < 20 || TemperaturaActual > 28)
                    {
                        alerta = "TEMPERATURA INCORRECTA";
                    }
                }
                else
                {
                    if (HumedadSuelo > 20)
                    {
                        alerta = "ALTA HUMEDAD";
                    }
                    else if (TemperaturaActual < 25 || TemperaturaActual > 35)
                    {
                        alerta = "TEMPERATURA INCORRECTA";
                    }
                }

                return $"SECTOR: {NombreSector.ToUpper()} - CULTIVO: {TipoCultivo} - ALERTA: {alerta}";
            }
        }
        public void SimularClima()
        {
            int nuevaHumedad = _humedadSuelo - 5;
            int nuevaTemperatura = _temperaturaActual + 1;

            HumedadSuelo = nuevaHumedad;
            TemperaturaActual = nuevaTemperatura;
        }

        public void SimularClima(int humedad, int temperatura)
        {
            HumedadSuelo = humedad;
            TemperaturaActual = temperatura;
        }

        public void ControlAutomatico()
        {
            if (TipoCultivo == "TROPICAL")
            {
                if (HumedadSuelo < 60)
                {
                    SistemaRiegoActivo = true;
                }
                else
                {
                    SistemaRiegoActivo = false;
                }

                if (TemperaturaActual < 20)
                {
                    CalefaccionActiva = true;
                }
                else
                {
                    CalefaccionActiva = false;
                }
            }
            else
            {
                if (HumedadSuelo > 20)
                {
                    SistemaRiegoActivo = false;
                }
                else
                {
                    SistemaRiegoActivo = false;
                }

                if (TemperaturaActual < 25)
                {
                    CalefaccionActiva = true;
                }
                else if (TemperaturaActual > 35)
                {
                    CalefaccionActiva = false;
                }
                else
                {
                    CalefaccionActiva = false;
                }
            }
        }
    }
}