namespace Expedicao.Dominio.Pedidos;

public sealed class SituacaoDoPedido
{
    public static readonly SituacaoDoPedido Aprovado = new(1, "Aprovado");
    public static readonly SituacaoDoPedido Alocado = new(2, "Alocado");
    public static readonly SituacaoDoPedido EmTransito = new(3, "Em Trânsito");
    public static readonly SituacaoDoPedido Entregue = new(4, "Entregue");

    private SituacaoDoPedido(int ordem, string descricao)
    {
        Ordem = ordem;
        Descricao = descricao;
    }

    public int Ordem { get; }
    public string Descricao { get; }

    public override string ToString() => Descricao;
}
