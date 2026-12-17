using System;
using System.Globalization;
namespace ExercicioBeecrowd1066
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int valores;

            int contpar = 0;
            int contimpar = 0;
            int contpositivo = 0;
            int contnegativo = 0;

            valores = int.Parse(Console.ReadLine());

            if (valores % 2 == 0)
            {
                int par = valores;
                contpar++;
            }
            else
            {
                contimpar++;
            }
            if (valores > 0)
            {
                int positivo = valores;
                contpositivo++;
            }
            else if (valores < 0)
            {
                int negativo = valores;
                contnegativo++;
            }

            valores = int.Parse(Console.ReadLine());

            if (valores % 2 == 0)
            {
                int par = valores;
                contpar++;
            }
            else
            {
                contimpar++;
            }
            if (valores > 0)
            {
                int positivo = valores;
                contpositivo++;
            }
            else if (valores < 0)
            {
                int negativo = valores;
                contnegativo++;
            }

            valores = int.Parse(Console.ReadLine());

            if (valores % 2 == 0)
            {
                int par = valores;
                contpar++;
            }
            else
            {
                contimpar++;
            }
            if (valores > 0)
            {
                int positivo = valores;
                contpositivo++;
            }
            else if (valores < 0)
            {
                int negativo = valores;
                contnegativo++;
            }

            valores = int.Parse(Console.ReadLine());

            if (valores % 2 == 0)
            {
                int par = valores;
                contpar++;
            }
            else
            {
                contimpar++;
            }
            if (valores > 0)
            {
                int positivo = valores;
                contpositivo++;
            }
            else if (valores < 0)
            {
                int negativo = valores;
                contnegativo++;
            }

            valores = int.Parse(Console.ReadLine());

            if (valores % 2 == 0)
            {
                int par = valores;
                contpar++;
            }
            else
            {
                contimpar++;
            }
            if (valores > 0)
            {
                int positivo = valores;
                contpositivo++;
            }
            else if (valores < 0)
            {
                int negativo = valores;
                contnegativo++;
            }
            Console.WriteLine(contpar + " valor(es) par(es)");
            Console.WriteLine(contimpar + " valor(es) impar(es)");
            Console.WriteLine(contpositivo + " valor(es) positivo(s)");
            Console.WriteLine(contnegativo + " valor(es) negativo(s)");
        }
    }
}
