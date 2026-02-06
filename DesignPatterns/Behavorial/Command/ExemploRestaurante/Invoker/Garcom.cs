using System;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Command;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.ConcreteCommand;

namespace DesignPatterns.Behavorial.Command.ExemploRestaurante.Invoker;

public class Garcom : ICommand
{
    private Pedido _pedido;

    public Garcom(Pedido pedido)
    {
        _pedido = pedido;
    }
    public void Execute()
    {
        _pedido.Execute();
    }
}
