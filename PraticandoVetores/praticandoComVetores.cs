using System.Globalization;


int idade = int.Parse(Console.ReadLine());
char sexo = char.Parse(Console.ReadLine());
double altura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

string[] vet = Console.ReadLine().Split(' ');
string nome = vet[0];
char sexoDaPessoa = char.Parse(vet[1]);
int idadeDaPessoa = int.Parse(vet[2]);
double alturaDaPessoa = double.Parse(vet[3], CultureInfo.InvariantCulture);

Console.WriteLine("Você digitou:");
Console.WriteLine(idade);
Console.WriteLine(sexo);
Console.WriteLine(altura.ToString("F2", CultureInfo.InvariantCulture));
Console.WriteLine(nome);
Console.WriteLine(sexoDaPessoa);
Console.WriteLine(idadeDaPessoa);
Console.WriteLine(alturaDaPessoa.ToString("F2", CultureInfo.InvariantCulture));

// Fim do Code
