using System;

namespace SolidDemo.OCP;

public interface IRegraAdicaoItem
{
    bool ESatisfeitaPor(Pedido pedido, ItemPedido item);
    string MensagemErro { get; }
}
