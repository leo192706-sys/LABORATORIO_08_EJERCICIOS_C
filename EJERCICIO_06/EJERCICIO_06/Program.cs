using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EJERCICIO_06
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double m3, costo;

            Console.WriteLine("=== RECIBO DE AGUA ===");
            Console.Write("Ingrese el consumo en m3: ");
            m3 = double.Parse(Console.ReadLine());

            // Llamada a la función
            costo = CalcularCostoAgua(m3);

            // Llamada al procedimiento
            MostrarRecibo(m3, costo);
        }

        // Función para calcular el costo del agua
        static double CalcularCostoAgua(double m3)
        {
            double costo;

            if (m3 <= 20)
            {
                costo = m3 * 1.80;
            }
            else
            {
                costo = (20 * 1.80) + ((m3 - 20) * 2.50);
            }

            return costo;
        }

        // Procedimiento para mostrar el recibo
        static void MostrarRecibo(double m3, double costo)
        {
            Console.WriteLine("\n=== RECIBO FINAL ===");
            Console.WriteLine($"Consumo: {m3} m3");
            Console.WriteLine($"Costo total: S/ {costo:F2}");
        }
    
    }
}
