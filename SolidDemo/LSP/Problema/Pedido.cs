using System;

namespace SolidDemo.LSP.Problema;

// VIOLAÇÃO DO LSP

public abstract class Pedido
{
    // ... propriedades Id, Itens, ValorTotal

    // O contrato diz: "Todo pedido sabe gerar sua etiqueta de envio"
    public virtual string GerarEtiquetaDeEnvio()
    {
        return "Etiqueta Padrão Transportadora";
    }
}

public class PedidoFisico : Pedido
{
    // Tudo ok aqui, ele usa a implementação base ou sobrescreve corretamente.
}

public class PedidoDigital : Pedido
{
    public override string GerarEtiquetaDeEnvio()
    {
        // AQUI ESTÁ A VIOLAÇÃO!
        // Um pedido digital não tem frete, não tem caixa, não tem etiqueta.
        // O desenvolvedor lança uma exceção porque o método "não faz sentido" aqui.
        throw new NotImplementedException("Pedido digital não possui envio físico.");
    }
}

