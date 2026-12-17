using System;
using System.Globalization;
namespace ExercicoBeecrowd1114
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int senha;
            do
            {
                senha = int.Parse(Console.ReadLine());
                if (senha != 2002)
                {
                    Console.WriteLine("Senha Invalida");
                }
            }
            while (senha != 2002);
            Console.WriteLine("Acesso Permitido");
        }
    }
}
