Console.WriteLine("Qual é seu nome completo?");
string nomeCompleto = Console.ReadLine();
Console.WriteLine("Quantos quartos tem na sua casa?");
int numerosQuartos = int.Parse(Console.ReadLine());
Console.WriteLine("Qual é o valor do produto?");
int valorProduto = int.Parse(Console.ReadLine());

Console.WriteLine("Qual seu ultimo nome, idade e altura?");
string[] vet = Console.ReadLine().Split(' ');
string ultimoNome = vet[0];
int idade = int.Parse(vet[1]);
double altura = double.Parse(vet[2]);

Console.WriteLine(nomeCompleto);
Console.WriteLine(numerosQuartos);
Console.WriteLine(valorProduto);
Console.WriteLine(ultimoNome);
Console.WriteLine(idade);
Console.WriteLine(altura);



