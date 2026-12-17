using System;
using System.Globalization;
namespace ExercicioBeacrowd1117
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double[] notas = new double[2];
            for (int i = 0; i < 2; i++)
            {
                double nota = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

                while (nota < 0.0 || nota > 10.0)
                {
                    Console.WriteLine("nota invalida");
                    nota = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                }
                notas[i] = nota;
            }
            double media = (notas[0] + notas[1]) / 2;
            Console.WriteLine("media = " + media.ToString("F2",CultureInfo.InvariantCulture));
        }
    }
}
