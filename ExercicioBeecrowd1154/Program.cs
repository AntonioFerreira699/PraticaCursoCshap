using System;
using System.Globalization;
namespace ExercicioBeecrowd1154
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int idade = int.Parse(Console.ReadLine());
            int soma = 0;
            int contador = 0;

            while (idade >= 0)
            {
                soma += idade;
                contador++;
                idade = int.Parse(Console.ReadLine());
            }

            double media = (double)soma / contador;
            Console.WriteLine(media.ToString("F2", CultureInfo.InvariantCulture));
        }
    }
}
