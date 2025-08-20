using System;

namespace BienesRaices
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== EMPRESA DE BIENES RAÍCES ===");

            // Entrada de datos
            Console.Write("Ingrese el costo de la casa: ");
            double costoCasa = double.Parse(Console.ReadLine());

            Console.Write("Ingrese los ingresos del comprador: ");
            double ingresos = double.Parse(Console.ReadLine());

            Console.Write("¿Es cabeza de familia? (s/n): ");
            bool cabezaFamilia = Console.ReadLine().ToLower() == "s";

            // Cálculos con métodos
            double enganche = CalcularEnganche(costoCasa, ingresos);
            double cuotaMensual = CalcularCuota(costoCasa, ingresos, cabezaFamilia);

            // Salida
            Console.WriteLine($"\nEnganche: {enganche:C}");
            Console.WriteLine($"Cuota mensual: {cuotaMensual:C}");
        }

        // Método para calcular enganche
        static double CalcularEnganche(double costo, double ingresos)
        {
            double porcentaje = ingresos < 600000 ? 0.15 : 0.30;
            return costo * porcentaje;
        }

        // Método para calcular cuota mensual
        static double CalcularCuota(double costo, double ingresos, bool cabezaFamilia)
        {
            int anios = ingresos < 600000 ? 10 : 7;
            int meses = anios * 12;

            double enganche = CalcularEnganche(costo, ingresos);
            double restante = costo - enganche;

            double cuota = restante / meses;

            if (cabezaFamilia)
                cuota *= 0.97; // descuento del 3%

            return cuota;
        }
    }
}
