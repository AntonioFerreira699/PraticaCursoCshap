using System;
using System.Globalization;

string nomeESobrenome = (Console.ReadLine());
int numeroDeQuartos = int.Parse(Console.ReadLine());
double precoDoProduto = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

string[] vetor = Console.ReadLine().Split(' ');
string sobrenome = vetor[0];
int idade = int.Parse(vetor[1]);
double altura = double.Parse(vetor[2], CultureInfo.InvariantCulture);

Console.WriteLine(nomeESobrenome);
Console.WriteLine(numeroDeQuartos);
Console.WriteLine(precoDoProduto.ToString("F2", CultureInfo.InvariantCulture));
Console.WriteLine(sobrenome);
Console.WriteLine(idade);
Console.WriteLine(altura.ToString("F2", CultureInfo.InvariantCulture));

//Fim do Code




