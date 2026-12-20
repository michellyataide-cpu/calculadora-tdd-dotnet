# Calculadora TDD com .NET Core

Projeto desenvolvido para o desafio **Blindando Seu Código com TDD e Testes Unitários Usando .NET Core**, da Formação Quality Assurance (QA) Experience da DIO.

A proposta é blindar o código com testes unitários seguindo a metodologia **TDD (Test-Driven Development)** — ciclo Red → Green → Refactor — usando **xUnit** como framework de testes.

## Funcionalidades

A classe `Calculadora` implementa as operações básicas registrando cada operação em um histórico:

- `Somar(valor1, valor2)`
- `Subtrair(valor1, valor2)`
- `Multiplicar(valor1, valor2)`
- `Dividir(valor1, valor2)` — lança `DivideByZeroException` ao dividir por zero
- `Historico()` — retorna as 3 últimas operações realizadas, da mais recente para a mais antiga

## Estrutura

```
Calculadora/         Projeto principal (console) com a lógica da calculadora
Calculadora.Tests/   Projeto de testes unitários com xUnit
```

## Como rodar

Pré-requisito: SDK do .NET 8.

Executar a aplicação:

```bash
dotnet run --project Calculadora
```

Executar os testes unitários:

```bash
dotnet test
```

Executar os testes coletando cobertura de código:

```bash
dotnet test --collect:"XPlat Code Coverage"
```

## Testes

Os testes cobrem:

- Soma, subtração, multiplicação e divisão com diferentes cenários (`[Theory]` + `[InlineData]`, incluindo valores negativos e zero)
- Divisão por zero lançando exceção (`Assert.Throws`)
- Histórico retornando no máximo as 3 últimas operações, na ordem correta
- Histórico vazio e com menos de 3 operações

Meta de cobertura definida para o projeto: **80%** ou mais das linhas da lógica da calculadora.
