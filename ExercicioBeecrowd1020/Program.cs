using System;
using System.Globalization;
namespace ExercicioBeecrowd1020
{
    internal class Program
    {
        static void Main(string[] args)
        {

            int idadeEmDias, anos, meses, dias, resultadoFinal;

            idadeEmDias = int.Parse(Console.ReadLine());
            anos = idadeEmDias / 365;
            meses = (idadeEmDias % 365) / 30;
            dias = (idadeEmDias % 365) % 30;

            Console.WriteLine(anos + " ano(s)");
            Console.WriteLine(meses + " mes(es)");
            Console.WriteLine(dias + " dia(s)");

        }
    }
}
