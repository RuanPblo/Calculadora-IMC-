using Xunit;
using Calculadora_IMC_WEB.Services;

namespace Teste_IMC_xUnit;

public class UnitTest1
{
    // ===== TESTES CORRETOS =====

    [Fact]
    public void CalcularIMC_PesoNormal()
    {
        var servico = new ImcCalculatorService();

        var resultado = servico.CalcularImc(70.0, 1.75);

        Assert.Equal(22.86, Math.Round(resultado.Imc, 2));
    }

    [Fact]
    public void CalcularIMC_AbaixoDoPeso()
    {
        var servico = new ImcCalculatorService();

        var resultado = servico.CalcularImc(50.0, 1.75);

        Assert.Equal(16.33, Math.Round(resultado.Imc, 2));
    }

    [Fact]
    public void ObterClassificacao_PesoNormal()
    {
        var servico = new ImcCalculatorService();

        string classificacao = servico.ObterClassificacao(22.0);

        Assert.Equal("Peso normal", classificacao);
    }

    [Fact]
    public void ObterClassificacao_Sobrepeso()
    {
        var servico = new ImcCalculatorService();

        string classificacao = servico.ObterClassificacao(27.5);

        Assert.Equal("Sobrepeso", classificacao);
    }

    // ===== TESTES ERRADOS =====

    [Fact]
    public void CalcularIMC_Sobrepeso()
    {
        var servico = new ImcCalculatorService();

        var resultado = servico.CalcularImc(85.0, 1.75);

        Assert.Equal(20.00, Math.Round(resultado.Imc, 2)); // Errado
    }

    [Fact]
    public void CalcularIMC_Obesidade()
    {
        var servico = new ImcCalculatorService();

        var resultado = servico.CalcularImc(110.0, 1.75);

        Assert.Equal(50.00, Math.Round(resultado.Imc, 2)); // Errado
    }

    [Fact]
    public void ObterClassificacao_AbaixoDoPeso()
    {
        var servico = new ImcCalculatorService();

        string classificacao = servico.ObterClassificacao(17.5);

        Assert.Equal("Sobrepeso", classificacao); // Errado
    }

    [Fact]
    public void ObterClassificacao_Obesidade()
    {
        var servico = new ImcCalculatorService();

        string classificacao = servico.ObterClassificacao(35.0);

        Assert.Equal("Abaixo do peso", classificacao); // Errado
    }
}g