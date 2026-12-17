using System;
using System.Globalization;
namespace ExercicioBecrowd1011
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Double raio, volume, pi = 3.14159;
            raio = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
            volume = (4.0 / 3) * pi * Math.Pow(raio, 3);
            Console.WriteLine("VOLUME = " + volume.ToString("F3", CultureInfo.InvariantCulture));  
        }
    }
}
