using SolidDemo.OCP;
using SolidDemo.SRP;

var pedido = new Pedido();


var regrasDoPedido = new IRegraAdicaoItem[]
    {
        new LimiteItensPorPedido(3),
        new ApenasProdutosNacionais()
    };


pedido.AdicionarItem(new ItemPedido("Notebook Dell", 5000m, "BR"), regrasDoPedido);
//pedido.AdicionarItem(new ItemPedido("Mouse Logitech", 200m, "CN"), regrasDoPedido);

// Cenário 1: Cliente Premium
// O pedido se comporta de uma maneira
var totalPremium = pedido.CalcularTotalComDesconto(new DescontoClientePremium());
Console.WriteLine($"Total Premium: {totalPremium}"); // 4680 (10% off)

// Cenário 2: Natal
// O MESMO pedido estende seu comportamento sem ser modificado internamente
var totalNatal = pedido.CalcularTotalComDesconto(new DescontoPromocionalNatal());
Console.WriteLine($"Total Natal: {totalNatal}"); // 5150 (50 reais off)
