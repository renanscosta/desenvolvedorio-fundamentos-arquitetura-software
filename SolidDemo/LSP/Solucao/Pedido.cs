using System;

namespace SolidDemo.LSP.Solucao;

public abstract class Pedido
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public decimal ValorTotal { get; protected set; }
    // Outros métodos comuns como CalcularTotal() do exemplo anterior...
}

// Pedido Físico É UM Pedido E TAMBÉM É Enviável
public class PedidoFisico : Pedido, IPedidoEnviavel
{
    public string GerarEtiquetaDeEnvio()
    {
        return $"Etiqueta para correios - ID: {Id}";
    }
}

// Pedido Digital É UM Pedido, mas NÃO implementa IEnviavel
public class PedidoDigital : Pedido
{
    public string GerarLinkDeDownload()
    {
        return $"http://download.meusite.com/{Id}";
    }
}
