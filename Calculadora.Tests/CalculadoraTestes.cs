using CalculadoraTdd;

namespace CalculadoraTestes;

public class CalculadoraTestes
{
    private readonly Calculadora _calculadora;

    public CalculadoraTestes()
    {
        _calculadora = new Calculadora();
    }

    [Theory]
    [InlineData(1, 2, 3)]
    [InlineData(4, 5, 9)]
    [InlineData(-1, 1, 0)]
    [InlineData(0, 0, 0)]
    public void Somar_DeveRetornarSomaDosValores(int valor1, int valor2, int resultadoEsperado)
    {
        int resultado = _calculadora.Somar(valor1, valor2);

        Assert.Equal(resultadoEsperado, resultado);
    }

    [Theory]
    [InlineData(5, 2, 3)]
    [InlineData(10, 10, 0)]
    [InlineData(0, 5, -5)]
    public void Subtrair_DeveRetornarDiferencaDosValores(int valor1, int valor2, int resultadoEsperado)
    {
        int resultado = _calculadora.Subtrair(valor1, valor2);

        Assert.Equal(resultadoEsperado, resultado);
    }

    [Theory]
    [InlineData(2, 3, 6)]
    [InlineData(5, 0, 0)]
    [InlineData(-2, 4, -8)]
    public void Multiplicar_DeveRetornarProdutoDosValores(int valor1, int valor2, int resultadoEsperado)
    {
        int resultado = _calculadora.Multiplicar(valor1, valor2);

        Assert.Equal(resultadoEsperado, resultado);
    }

    [Theory]
    [InlineData(10, 2, 5)]
    [InlineData(9, 3, 3)]
    [InlineData(0, 5, 0)]
    public void Dividir_DeveRetornarQuocienteDosValores(int valor1, int valor2, int resultadoEsperado)
    {
        int resultado = _calculadora.Dividir(valor1, valor2);

        Assert.Equal(resultadoEsperado, resultado);
    }

    [Fact]
    public void Dividir_PorZero_DeveLancarExcecao()
    {
        Assert.Throws<DivideByZeroException>(() => _calculadora.Dividir(10, 0));
    }

    [Fact]
    public void Historico_DeveRetornarUltimasTresOperacoes()
    {
        _calculadora.Somar(1, 1);
        _calculadora.Subtrair(5, 2);
        _calculadora.Multiplicar(2, 3);
        _calculadora.Dividir(10, 2);

        List<string> historico = _calculadora.Historico();

        Assert.Equal(3, historico.Count);
        Assert.Equal("10 / 2 = 5", historico[0]);
        Assert.Equal("2 * 3 = 6", historico[1]);
        Assert.Equal("5 - 2 = 3", historico[2]);
    }

    [Fact]
    public void Historico_SemOperacoes_DeveRetornarListaVazia()
    {
        List<string> historico = _calculadora.Historico();

        Assert.Empty(historico);
    }

    [Fact]
    public void Historico_ComMenosDeTresOperacoes_DeveRetornarTodas()
    {
        _calculadora.Somar(2, 2);

        List<string> historico = _calculadora.Historico();

        Assert.Single(historico);
        Assert.Equal("2 + 2 = 4", historico[0]);
    }
}
