using System;
using System.Globalization;
namespace ExercicioBeecrowd1009
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string nomeVendedor;
            double salarioFixo, totalVendas, salarioFinal;
            nomeVendedor = Console.ReadLine();
            salarioFixo = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            totalVendas = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            salarioFinal = salarioFixo + (totalVendas * 0.15);
            Console.WriteLine("TOTAL = " + "R$ " + salarioFinal.ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}
