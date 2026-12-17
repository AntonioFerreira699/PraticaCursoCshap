using System;
using System.Globalization;
namespace ExercicioBeecrowd1045
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double A, B, C, valor1, valor2, valor3;
            string[] vet = Console.ReadLine().Split(' ');

            valor1 = double.Parse(vet[0], CultureInfo.InvariantCulture);
            valor2 = double.Parse(vet[1], CultureInfo.InvariantCulture);
            valor3 = double.Parse(vet[2], CultureInfo.InvariantCulture);

            if (valor1 > valor2 && valor1 > valor3)
            {
                A = valor1;
                if (valor2 > valor3)
                {
                    B = valor2;
                    C = valor3;
                }
                else
                {
                    B = valor3;
                    C = valor2;
                }
            }
            else if (valor2 > valor3)
            {
                A = valor2;
                if (valor1 > valor3)
                {
                    B = valor1;
                    C = valor3;
                }
                else
                {
                    B = valor3;
                    C = valor1;
                }
            }
            else
            {
                A = valor3;
                if (valor1 > valor2)
                {
                    B = valor1;
                    C = valor2;
                }
                else
                {
                    B = valor2;
                    C = valor1;
                }
            }
            if (A >= B + C)
            {
                Console.WriteLine("NAO FORMA TRIANGULO");
            }
            else
            {
                if (A * A == B * B + C * C)
                {
                    Console.WriteLine("TRIANGULO RETANGULO");
                }
                else if (A * A > B * B + C * C)
                {
                    Console.WriteLine("TRIANGULO OBTUSANGULO");
                }
                else if (A * A < B * B + C * C)
                {
                    Console.WriteLine("TRIANGULO ACUTANGULO");
                }
                if (A == B && B == C)
                {
                    Console.WriteLine("TRIANGULO EQUILATERO");
                }
                else if (A == B || A == C || B == C)
                {
                    Console.WriteLine("TRIANGULO ISOSCELES");
                }
            
            }

        }    
    }
}
