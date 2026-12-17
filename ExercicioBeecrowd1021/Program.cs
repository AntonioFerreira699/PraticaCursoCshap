using System;
using System.Globalization;
namespace ExercicioBeecrowd1021
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double N, nota100, nota50, nota20, nota10, nota5, nota2, moeda1, moeda50, moeda25, moeda10, moeda05, moeda01;
            
            N = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

           
            long resto = (long)(N * 100 + 0.5);

            
             nota100 = resto / 10000;
            resto %= 10000; 

             nota50 = resto / 5000;
            resto %= 5000;

             nota20 = resto / 2000;
            resto %= 2000;

             nota10 = resto / 1000;
            resto %= 1000;

             nota5 = resto / 500;
            resto %= 500;

             nota2 = resto / 200;
            resto %= 200;

             moeda1 = resto / 100;
            resto %= 100;

             moeda50 = resto / 50;
            resto %= 50;

             moeda25 = resto / 25;
            resto %= 25;

             moeda10 = resto / 10;
            resto %= 10;

             moeda05 = resto / 5;
            resto %= 5;
            
            moeda01 = resto;

            Console.WriteLine("NOTAS:");
            Console.WriteLine(nota100 + " nota(s) de R$ 100.00");
            Console.WriteLine(nota50 + " nota(s) de R$ 50.00");
            Console.WriteLine(nota20 + " nota(s) de R$ 20.00");
            Console.WriteLine(nota10 + " nota(s) de R$ 10.00");
            Console.WriteLine(nota5 + " nota(s) de R$ 5.00");
            Console.WriteLine(nota2 + " nota(s) de R$ 2.00");
            Console.WriteLine("MOEDAS:");
            Console.WriteLine(moeda1 + " moeda(s) de R$ 1.00");
            Console.WriteLine(moeda50 + " moeda(s) de R$ 0.50");
            Console.WriteLine(moeda25 + " moeda(s) de R$ 0.25");
            Console.WriteLine(moeda10 + " moeda(s) de R$ 0.10");
            Console.WriteLine(moeda05 + " moeda(s) de R$ 0.05");
            Console.WriteLine(moeda01 + " moeda(s) de R$ 0.01");
        }
    }
}