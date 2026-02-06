using System;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Command;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.ConcreteCommand;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Invoker;
using DesignPatterns.Behavorial.Command.ExemploRestaurante.Receiver;

namespace DesignPatterns.Behavorial.Command.ExemploRestaurante.Client;

public class ExecutorCommandRestaurante
{
    public static void Executar()
    {
        // Receiver
        Chefe chefe = new Chefe();
        //commands
        Stack<ICommand> commands = new Stack<ICommand>();

        // Concrete Commands
        var pedidoPrato = new Pedido("Prato");
        var pedidoSobremesa = new Pedido("Sobremesa");

        commands.Push(new Garcom(pedidoSobremesa));
        commands.Push(new Garcom(pedidoPrato));

        while (commands.Count > 0)
        {
            var command = commands.Pop();
            command.Execute();
        }

        // Invokers
        // var garcom1 = new Garcom(pedidoPrato);
        // var garcom2 = new Garcom(pedidoSobremesa);

        // // Execute commands
        // garcom1.Execute();
        // garcom2.Execute();
    }
}
