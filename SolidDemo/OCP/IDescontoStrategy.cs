using System;

namespace SolidDemo.OCP;

public interface IDescontoStrategy
{
    decimal CalcularDesconto(decimal valor);
}
