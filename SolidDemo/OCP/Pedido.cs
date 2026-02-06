using System;

namespace SolidDemo.OCP;

public class Pedido
{
    public Guid Id { get; private set; }
    private readonly List<ItemPedido> _itens = new();
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    public Pedido()
    {
        Id = Guid.NewGuid();
    }

    public void AdicionarItem(ItemPedido item, params IRegraAdicaoItem[] regras)
    {
        foreach (var regra in regras)
        {
            if (!regra.ESatisfeitaPor(this, item))
            {
                // Fail Fast Validation
                throw new InvalidOperationException($"Falha ao adicionar item: {regra.MensagemErro}");
            }
        }

        _itens.Add(item);
    }

    public decimal ValorTotal => _itens.Sum(i => i.Valor);

    // OCP em ação: O comportamento de calcular o total final 
    // é estendido através da injeção da estratégia.
    public decimal CalcularTotalComDesconto(IDescontoStrategy regraDeDesconto)
    {
        var desconto = regraDeDesconto.CalcularDesconto(this.ValorTotal);

        // Garantir que o desconto não seja maior que o total (Invariant de Domínio)
        if (desconto > ValorTotal) desconto = ValorTotal;

        return ValorTotal - desconto;
    }
}

public record ItemPedido(string Produto, decimal Valor, string Origem);
