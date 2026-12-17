using System;
using System.Globalization;
namespace ExercicioBeecrowd1018
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int N, quociente, resto, nota100, nota50, nota20, nota10, nota5, nota2, moeda1;

            N = int.Parse(Console.ReadLine());

            quociente = N / 100;
            resto = N % 100;
            nota100 = quociente;
            quociente = resto / 50;
            resto = resto % 50;
            nota50 = quociente;
            quociente = resto / 20;
            resto = resto % 20;
            nota20 = quociente;
            quociente = resto / 10;
            resto = resto % 10;
            nota10 = quociente;
            quociente = resto / 5;
            resto = resto % 5;
            nota5 = quociente;
            quociente = resto / 2;
            resto = resto % 2;
            nota2 = quociente;
            moeda1 = resto;

            Console.WriteLine(N);
            Console.WriteLine(nota100 + " nota(s) de R$ 100,00");
            Console.WriteLine(nota50 + " nota(s) de R$ 50,00");
            Console.WriteLine(nota20 + " nota(s) de R$ 20,00");
            Console.WriteLine(nota10 + " nota(s) de R$ 10,00");
            Console.WriteLine(nota5 + " nota(s) de R$ 5,00");
            Console.WriteLine(nota2 + " nota(s) de R$ 2,00");
            Console.WriteLine(moeda1 + " nota(s) de R$ 1,00");

        }
    }
}
