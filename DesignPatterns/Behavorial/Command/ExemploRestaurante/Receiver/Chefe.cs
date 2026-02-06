using System;

namespace DesignPatterns.Behavorial.Command.ExemploRestaurante.Receiver;

public class Chefe : ReceptorAbstract
{
    public Chefe() : base("Prato")
    {
    }

    public override void Preparar()
    {
        Console.WriteLine("O chefe está preparando o prato.");
    }
}
