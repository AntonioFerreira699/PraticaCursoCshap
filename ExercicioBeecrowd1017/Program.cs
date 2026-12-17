using System;
using System.Globalization; 
namespace ExercicioBeecrowd1017
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int tempoViagem, velocidadeMedia, calculoDeViagem;
            double litrosNecessarios;
            tempoViagem = int.Parse(Console.ReadLine());
            velocidadeMedia = int.Parse(Console.ReadLine());
            calculoDeViagem = tempoViagem * velocidadeMedia;
            litrosNecessarios = calculoDeViagem / 12.0;

            Console.WriteLine(litrosNecessarios.ToString("F3", CultureInfo.InvariantCulture));
        }
    }
}
