using System;

namespace SolidDemo.OCP;

public class LimiteItensPorPedido : IRegraAdicaoItem
{
    private readonly int _limite;

    public LimiteItensPorPedido(int limite)
    {
        _limite = limite;
    }

    public string MensagemErro => $"O limite de {_limite} itens foi atingido.";

    public bool ESatisfeitaPor(Pedido pedido, ItemPedido item)
    {
        // A regra acessa o estado atual do pedido para decidir
        return pedido.Itens.Count < _limite;
    }
}

public class ApenasProdutosNacionais : IRegraAdicaoItem
{
    public string MensagemErro => "Apenas produtos nacionais permitidos neste pedido.";

    public bool ESatisfeitaPor(Pedido pedido, ItemPedido item)
    {
        // Imagine que o item tenha uma propriedade Origem
        return item.Origem == "BR";
    }
}
