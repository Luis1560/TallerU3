using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== TALLER DE MOTOS === \n");

            Cliente cliente = new Cliente();

            Console.Write("Nombre del cliente: ");
            cliente.Nombre = Console.ReadLine();

            Console.Write("Modelo de la moto: ");
            cliente.Modelo = Console.ReadLine();

            Console.WriteLine("\nTipo de servicio:");
            Console.WriteLine("1. Básico");
            Console.WriteLine("2. Intermedio");
            Console.WriteLine("3. Completo");
            Console.Write("Seleccione (1-3): ");
            cliente.Tipo_Servicio = Convert.ToInt32(Console.ReadLine());

            Console.Write("¿Cuántos servicios ha realizado este mes?: ");
            int cantidadServicios = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine();
            cliente.ProcesarInfo(cantidadServicios);

            Console.WriteLine("\nPresione una tecla para salir...");
            Console.ReadKey();
        }
    }
}
