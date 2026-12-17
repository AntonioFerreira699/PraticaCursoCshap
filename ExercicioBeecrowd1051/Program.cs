using System;
using System.Globalization;
namespace ExercicioBeecrowd1051
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            double imposto = 0.00;

            if (salario <= 2000.00)
            {
                 imposto = 0.00;
            }
            else if (salario <= 3000.00)
            {
                 imposto = (salario - 2000.00) * 0.08;
            }
            else if (salario <= 4500.00)
            {
                 imposto = (salario - 3000.00) * 0.18 + 1000.00 * 0.08;
            }
            else if (salario > 4500.00)
            {
                imposto = (salario - 4500.00) * 0.28 + 1500.00 * 0.18 + 1000.00 * 0.08;
            }
            if (imposto == 0.00)
            {
                Console.WriteLine("Isento");
            }
            else
            {
                Console.WriteLine("R$ " + imposto.ToString("F2", CultureInfo.InvariantCulture));
            }
        }
    }
}
