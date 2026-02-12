using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PrimerParcialOrientada
{
    class Evento
    {
        private string nombreEvento;
        private DateTime fechaEvento;
        private string tipoEvent;
        private int capacidadMaxima;
        private double costoBase;

        public Evento()
        {
            nombreEvento = "";
            fechaEvento = DateTime.Now;
            tipoEvent = "";
            capacidadMaxima = 400;
            costoBase = 10000;
        }

        public void LeerDatos()
        {
            Console.WriteLine("Ingrese el nombre del evento:");
            nombreEvento = Console.ReadLine();
            Console.WriteLine("Ingrese la fecha del evento (formato: dd/MM/yyyy):");
            fechaEvento = DateTime.ParseExact(Console.ReadLine(), "dd/MM/yyyy", null);
            Console.WriteLine("Ingrese el tipo de evento:");
            tipoEvent = Console.ReadLine();
            
          
        }

        public double CalcularCostoTotal()
        {
            double costoTotal = costoBase;
            switch (tipoEvent)
            {
                case "conferencia":
                    costoTotal = 0.30; 
                    break;
                case "taller":
                    costoTotal = 0.20; 
                    break;
                case "congreso":
                    costoTotal = 0.15; 
                    break;
                case "seminario":
                    costoTotal = 0.10; 
                    break;
                default:
                    costoTotal = 0;
                    break;
            }
            return costoBase + (costoBase * costoTotal);
        }
        public void MostrarDatos()
        {
            Console.WriteLine("Nombre del evento: " + nombreEvento);
            Console.WriteLine("Fecha del evento: " + fechaEvento.ToString("dd/MM/yyyy"));
            Console.WriteLine("Tipo de evento: " + tipoEvent);
            Console.WriteLine("Capacidad máxima:" + capacidadMaxima);
            Console.WriteLine("Costo base:$" + costoBase);
            Console.WriteLine("Costo total: " + CalcularCostoTotal());
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Evento evento1 = new Evento();

            evento1.LeerDatos();
            evento1.MostrarDatos();

            Console.ReadKey();
        }
    }
}

