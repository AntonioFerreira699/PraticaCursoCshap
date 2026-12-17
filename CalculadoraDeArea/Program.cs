using System.Globalization;

//Entrada de Dados

double largura, comprimento, area, preco;
Console.WriteLine("Qual a largura?");
largura = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
Console.WriteLine("Qual o comprimento?");
comprimento = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);
Console.WriteLine("Qual o preço por metro quadrado?");
preco = double.Parse(Console.ReadLine(), CultureInfo.InvariantCulture);

//Processamento de Dados

double areaTotal = largura * comprimento;
double precoTotal = areaTotal * preco;

//Saida de Dados

Console.WriteLine("A area total é = " + areaTotal.ToString("F2", CultureInfo.InvariantCulture));
Console.WriteLine("O calculo final é = " + areaTotal.ToString("F2", CultureInfo.InvariantCulture) + " x " + preco.ToString("F2", CultureInfo.InvariantCulture));
Console.WriteLine("O preço final é = " + precoTotal.ToString("F2", CultureInfo.InvariantCulture));

//Fim do Programa



