using System;
using System.Globalization;
namespace ExercicioBeecrowd1060
{
    internal class Program
    {
        static void Main(string[] args)
        {

            double valores;
            int contagem_valores = 0;
            int valores_positivos = 0;

            do
            {

                valores = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                contagem_valores++;

                if (valores > 0)
                {
                    valores_positivos++;
                }
            } 
            while (contagem_valores < 6);

            Console.WriteLine(valores_positivos + " valores positivos");
        }
    }
}
