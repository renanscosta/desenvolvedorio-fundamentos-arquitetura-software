using System;

namespace SolidDemo.OCP;


public class DescontoPromocionalNatal : IDescontoStrategy
{
    public decimal CalcularDesconto(decimal valor)
    {
        return valor * 0.25m; // 25% de desconto
    }
}

public class DescontoClientePremium : IDescontoStrategy
{
    public decimal CalcularDesconto(decimal valor)
    {
        return valor * 0.15m; // 15% de desconto
    }
}
public class SemDesconto : IDescontoStrategy
{
    public decimal CalcularDesconto(decimal valor)
    {
        return 0; // Sem desconto
    }
}

