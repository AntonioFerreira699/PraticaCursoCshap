using System;
using System.Globalization;
namespace ExercicioBeecrowd1064
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double valores;
            int contagem_valores = 0;
            int valores_positivos = 0;
            int valores_negativos = 0;
            double media = 0.0;
            double soma = 0.0;
            do
            {

                valores = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                contagem_valores++;

                if (valores > 0)
                {
                    valores_positivos++;
                    soma += valores;
                }
                else
                {
                    valores_negativos++;
                }
             
            }

            while (contagem_valores < 6);
            media = soma / valores_positivos;

            Console.WriteLine(valores_positivos + " valores positivos");
            Console.WriteLine(media.ToString("F1", CultureInfo.InvariantCulture));
        }
    }
}
