using System;
using System.Globalization;
namespace ExercicioBeecrowd1010
{
    internal class Program
    {
        static void Main(string[] args)
        {
             int codigoPeca1, codigoPeca2, numeroPeca1, numeroPeca2;
             double valorPeca1, valorPeca2, total;

            string[] linha1 = Console.ReadLine().Split(' ');
             codigoPeca1 = int.Parse(linha1[0]);
             numeroPeca1 = int.Parse(linha1[1]);
             valorPeca1 = double.Parse(linha1[2], CultureInfo.InvariantCulture);

            string[] linha2 = Console.ReadLine().Split(' ');
             codigoPeca2 = int.Parse(linha2[0]);
             numeroPeca2 = int.Parse(linha2[1]);
             valorPeca2 = double.Parse(linha2[2], CultureInfo.InvariantCulture);
            
            total = valorPeca1 * numeroPeca1 + valorPeca2 * numeroPeca2;

            Console.WriteLine("VALOR A PAGAR: " + "R$ " + total.ToString("F2", CultureInfo.InvariantCulture));


        }
    }
}
