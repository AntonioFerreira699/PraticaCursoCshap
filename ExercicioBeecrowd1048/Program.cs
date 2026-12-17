using System;
using System.Globalization;
namespace ExercicioBeecrowd1048
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double salario = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

            double reajuste = 0.0;
            double percentual = 0.0;

            if (salario <= 400.00)
            {
                reajuste = salario * 0.15;
                percentual = 15.0;

            }
            else if (salario >= 400.01 && salario <= 800.00)
            {
                reajuste = salario * 0.12;
                    percentual = 12.00;

            }
            else if (salario >= 800.01 && salario <= 1200.00)
            {
                reajuste = salario * 0.10;
                percentual = 10.00;
            }
            else if (salario >= 1200.01 && salario <= 2000.00)
            {
                reajuste = salario * 0.07;
                percentual = 7.00;
            }
            else
            {
                reajuste = salario * 0.04;
                percentual = 4.00;
            }
            double salarioReajustado = salario + reajuste;

            Console.WriteLine("Novo salario: " + salarioReajustado.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Reajuste ganho: " + reajuste.ToString("F2", CultureInfo.InvariantCulture));
            Console.WriteLine("Em percentual: " + percentual + " %");
      

        }
    }
}
