using System;
using System.Globalization;
namespace ExercicioBeecrowd1016
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int distancia = int.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            int tempo = distancia * 2;
            Console.WriteLine(tempo + " minutos");

        }
    }
}
