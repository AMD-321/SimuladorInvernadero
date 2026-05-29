using SimuladorInvernadero;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimuladorInvernadero
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese nombre del sector: ");
            string nombreSector = Console.ReadLine();

            Console.Write("Ingrese tipo del cultivo (tropical o desertico): ");
            string tipoCultivo = Console.ReadLine();

            Invernadero invernadero = new Invernadero(nombreSector, tipoCultivo);

            int opcionSeleccionada = 0;
            while (opcionSeleccionada != 4)
            {
                Console.Clear();

                Console.WriteLine(" PANEL INVERNADERO ");

                Console.WriteLine(invernadero.ReporteEstado);

                Console.WriteLine($"Temperatura: {invernadero.TemperaturaActual} grados");
                Console.WriteLine($"Humedad: {invernadero.HumedadSuelo}%");
                Console.WriteLine($"Riego: {(invernadero.SistemaRiegoActivo ? "ACTIVO" : "INACTIVO")}");
                Console.WriteLine($"Calefaccion: {(invernadero.CalefaccionActiva ? "ACTIVA" : "INACTIVA")}");

                Console.WriteLine();

                Console.WriteLine("1- Forzar clima");
                Console.WriteLine("2- Pasar tiempo");
                Console.WriteLine("3- Ejecutar control automatico");
                Console.WriteLine("4- Salir");

                opcionSeleccionada = Convert.ToInt32(Console.ReadLine());

                switch (opcionSeleccionada)
                {
                    case 1:
                        Console.Write("Ingrese humedad: ");
                        int humedad = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Ingrese temperatura: ");
                        int temperatura = Convert.ToInt32(Console.ReadLine());

                        invernadero.SimularClima(humedad, temperatura);
                        break;

                    case 2:
                        invernadero.SimularClima();
                        break;

                    case 3:
                        invernadero.ControlAutomatico();
                        break;
                }
            }
        }
    }
}