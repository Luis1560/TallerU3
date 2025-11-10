using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Taller
{
    internal class Cliente
    {
        public string Nombre { get; set; }
        public string Modelo { get; set; }
        public int Tipo_Servicio { get; set; }

        private double descuento;


        public double Descuento(int cantidadServicios, double costo)
        {
            if (cantidadServicios >= 3)
            {
                descuento = costo * 0.15;
            }
            else
            {
                descuento = 0;
            }
            return descuento;
        }
        public void ProcesarInfo(int cantidadServicios)
        {
            double costo = 0;

            switch (Tipo_Servicio)
            {
                case 1:
                    costo = 500;
                    Console.WriteLine("Elegiste el servicio básico ($500) ");
                    break;
                case 2:
                    costo = 800;
                    Console.WriteLine("Elegiste el servicio Intermedio ($800) ");
                    break;
                case 3:
                    costo = 1200;
                    Console.WriteLine("Elegiste el servicio Completo ($1200) ");
                    break;
                default:
                    Console.WriteLine("Tipo de servicio no válido.");
                    break;
            }

            double montoDescuento = Descuento(cantidadServicios, costo);
            double total = costo - montoDescuento;

            

            if (montoDescuento > 0)
            {
                Console.WriteLine($"\nCliente: {Nombre}");
                Console.WriteLine($"Modelo de moto: {Modelo}");
                Console.WriteLine($"Servicios realizados este mes: {cantidadServicios}");
                Console.WriteLine($"Descuento aplicado del 15%: -${montoDescuento}");
            }else
            {
                Console.WriteLine($"\nCliente: {Nombre}");
                Console.WriteLine($"Modelo de moto: {Modelo}");
                Console.WriteLine($"Servicios realizados este mes: {cantidadServicios}");
                Console.WriteLine("No aplica descuento.");
            }

            Console.WriteLine($"Total a pagar: ${total}");
        }

    }
}