using Expedicao.Dominio.Lojas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Testes.Apoio;

public static class Exemplos
{
    public static readonly Loja LojaPrioritaria = new("Loja Centro", PrioridadeDaLoja.Alta);
    public static readonly Loja LojaComum = new("Loja Zona Sul", PrioridadeDaLoja.Baixa);

    public static Pedido PedidoDe(decimal pesoKg) => PedidoDaLoja(LojaComum, pesoKg);

    public static Pedido PedidoDaLoja(Loja loja, decimal pesoKg) => new(loja, pesoKg);

    public static Veiculo CaminhaoPequeno() => new FabricaDeCaminhaoPequeno().Registrar("PEQ1A23");

    public static Veiculo CaminhaoGrande() => new FabricaDeCaminhaoGrande().Registrar("GRD4B56");
}
