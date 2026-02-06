using System;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Command;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Invoker;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Receiver;

namespace DesignPatterns.Behavorial.Command.ExemploRestaurante.ConcreteCommand;

public class Pedido : ICommand
{
    private string Acao { get; set; }

    public Pedido(string acao)
    {
        Acao = acao;
    }

    public void Execute()
    {
        ReceptorAbstract receptor = Acao switch
        {
            "Prato" => new Chefe(),
            "Sobremesa" => new ChefeConfeiteiro(),
            _ => throw new InvalidOperationException("Ação desconhecida")
        };
        receptor.Preparar();
    }
}
