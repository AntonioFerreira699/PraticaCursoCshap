using System;
using System.Globalization;
namespace ExercicioBeecrowd1014
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int X;
            double Y, consumoMedio;
            X =  int.Parse(Console.ReadLine());
            Y = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            consumoMedio = X / Y;

            Console.WriteLine(consumoMedio.ToString("F3", CultureInfo.InvariantCulture) + " km/l");

        }
    }
}
