using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Dominio.Cargas.Estados;

public sealed class CargaCriada : EstadoDaCarga
{
    public override string Nome => "Criada";

    public override void Adicionar(Carga carga, Pedido pedido) => carga.IncluirPedido(pedido);

    public override void Alocar(Carga carga, Veiculo veiculo)
    {
        carga.VincularVeiculo(veiculo);
        carga.MudarPara(new CargaAlocada());
    }
}

public sealed class CargaAlocada : EstadoDaCarga
{
    public override string Nome => "Alocada";

    public override void Despachar(Carga carga)
    {
        carga.MarcarPedidosEmTransito();
        carga.MudarPara(new CargaEmTransito());
    }
}

public sealed class CargaEmTransito : EstadoDaCarga
{
    public override string Nome => "Em Trânsito";
    public override bool AguardaEntregas => true;

    public override void ConfirmarEntrega(Carga carga, Guid lojaId)
    {
        carga.EntregarPedidosDaLoja(lojaId);

        if (carga.TodasAsLojasForamAtendidas)
            Concluir(carga);
    }

    private static void Concluir(Carga carga)
    {
        carga.LiberarVeiculo();
        carga.MudarPara(new CargaEntregue());
    }
}

public sealed class CargaEntregue : EstadoDaCarga
{
    public override string Nome => "Entregue";
}
