using CalculadoraTdd;

var calculadora = new Calculadora();

Console.WriteLine($"Soma: 10 + 5 = {calculadora.Somar(10, 5)}");
Console.WriteLine($"Subtração: 10 - 5 = {calculadora.Subtrair(10, 5)}");
Console.WriteLine($"Multiplicação: 10 * 5 = {calculadora.Multiplicar(10, 5)}");
Console.WriteLine($"Divisão: 10 / 5 = {calculadora.Dividir(10, 5)}");

Console.WriteLine("\nHistórico das últimas operações:");
foreach (var operacao in calculadora.Historico())
{
    Console.WriteLine(operacao);
}
