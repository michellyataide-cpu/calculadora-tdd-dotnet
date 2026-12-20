namespace CalculadoraTdd;

public class Calculadora
{
    private readonly List<string> _historico = new();

    public int Somar(int valor1, int valor2)
    {
        int resultado = valor1 + valor2;
        RegistrarHistorico($"{valor1} + {valor2} = {resultado}");
        return resultado;
    }

    public int Subtrair(int valor1, int valor2)
    {
        int resultado = valor1 - valor2;
        RegistrarHistorico($"{valor1} - {valor2} = {resultado}");
        return resultado;
    }

    public int Multiplicar(int valor1, int valor2)
    {
        int resultado = valor1 * valor2;
        RegistrarHistorico($"{valor1} * {valor2} = {resultado}");
        return resultado;
    }

    public int Dividir(int valor1, int valor2)
    {
        if (valor2 == 0)
        {
            throw new DivideByZeroException("Não é possível dividir por zero.");
        }

        int resultado = valor1 / valor2;
        RegistrarHistorico($"{valor1} / {valor2} = {resultado}");
        return resultado;
    }

    public List<string> Historico()
    {
        return _historico.Take(3).ToList();
    }

    private void RegistrarHistorico(string operacao)
    {
        _historico.Insert(0, operacao);
    }
}
