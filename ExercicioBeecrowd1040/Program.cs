using System;
using System.Globalization;
namespace ExercicioBeecrowd1040
{
    internal class Program
    {
        static void Main(string[] args)
        {
            float N1, N2, N3, N4, N5, media, mediaFinal;

            string[] vet = Console.ReadLine().Split(' ');
            N1 = float.Parse(vet[0], CultureInfo.InvariantCulture);
            N2 = float.Parse(vet[1], CultureInfo.InvariantCulture);
            N3 = float.Parse(vet[2], CultureInfo.InvariantCulture);
            N4 = float.Parse(vet[3], CultureInfo.InvariantCulture);

            media = (N1 * 2f + N2 * 3f + N3 * 4f + N4 * 1f) / 10f;
            media = (float)Math.Floor(media * 10f) / 10f;
            if (media < 5.0f)
            {
                Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
                Console.WriteLine("Aluno reprovado.");

            }
            else if (media >= 7.0f)
            {
                Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
                Console.WriteLine("Aluno aprovado.");
            }
            else
            {
                Console.WriteLine("Media: " + media.ToString("F1", CultureInfo.InvariantCulture));
                Console.WriteLine("Aluno em exame.");
                N5 = float.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
                Console.WriteLine("Nota do exame: " + N5.ToString("F1", CultureInfo.InvariantCulture));
                mediaFinal = (media + N5) / 2f;
                if (mediaFinal >= 5.0f)
                {
                    Console.WriteLine("Aluno aprovado.");
                    Console.WriteLine("Media final: " + mediaFinal.ToString("F1", CultureInfo.InvariantCulture));
                }
                else
                {
                    Console.WriteLine("Aluno reprovado.");
                    Console.WriteLine("Media final: " + mediaFinal.ToString("F1", CultureInfo.InvariantCulture));
                }

            }
        }
    }
}
