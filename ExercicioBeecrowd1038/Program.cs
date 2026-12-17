using System;
using System.Globalization;
namespace ExercicioBeecrowd1038
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int codigo, quantidade;
            double COD1 = 4, COD2 = 4.5, COD3 = 5, COD4 = 2, COD5 = 1.5, total;

            string[] vet = Console.ReadLine().Split(' ');
            codigo = int.Parse(vet[0]);
            quantidade = int.Parse(vet[1]);
            if (codigo == 1)
            {
                total = COD1 * quantidade;
                Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            }
            else if (codigo == 2)
            {
                total = COD2 * quantidade;
                Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            }
            else if (codigo == 3)
            {
                total = COD3 * quantidade;
                Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            }
            else if (codigo == 4)
            {
                total = COD4 * quantidade;
                Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            }
            else if (codigo == 5)
            {
                total = COD5 * quantidade;
                Console.WriteLine("Total: R$ " + total.ToString("F2", CultureInfo.InvariantCulture));
            }

        }
    }
}
