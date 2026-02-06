using System;

namespace DesignPatterns.Behavorial.Command.ExemploRestaurante.Receiver;

public abstract class ReceptorAbstract
{
    public string TipoPedido { get; private set; }
    public abstract void Preparar();

    public ReceptorAbstract(string tipoPedido)
    {
        TipoPedido = tipoPedido;
    }

}
