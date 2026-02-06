using System;

namespace DesignPatterns.Behavorial.Command.ExemploRestaurante.Receiver;

public class ChefeConfeiteiro : ReceptorAbstract
{
    public ChefeConfeiteiro() : base("Sobremesa")
    {
    }
    public override void Preparar()
    {
        Console.WriteLine("O chefe confeiteiro está preparando a sobremesa.");
    }
}
