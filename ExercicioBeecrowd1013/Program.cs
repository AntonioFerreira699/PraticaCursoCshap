using System;
using System.Globalization;
namespace ExercicioBeecrowd1013
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valorA, valorB, valorC, maiorAB, maiorGeral;

            string[] valores = Console.ReadLine().Split(' ');
            valorA = int.Parse(valores[0]);
            valorB = int.Parse(valores[1]);
            valorC = int.Parse(valores[2]);

            maiorAB = (valorA + valorB + Math.Abs(valorA - valorB)) / 2;
            maiorGeral = (maiorAB + valorC + Math.Abs(maiorAB - valorC)) / 2;

            Console.WriteLine(maiorGeral + " eh o maior");


        }
    }
}