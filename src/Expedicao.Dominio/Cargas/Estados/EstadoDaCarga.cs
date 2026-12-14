using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Dominio.Cargas.Estados;

public abstract class EstadoDaCarga
{
    public abstract string Nome { get; }
    public virtual bool AguardaEntregas => false;

    public virtual void Adicionar(Carga carga, Pedido pedido) => Recusar("adicionar pedido");
    public virtual void Alocar(Carga carga, Veiculo veiculo) => Recusar("alocar em veículo");
    public virtual void Despachar(Carga carga) => Recusar("despachar");
    public virtual void ConfirmarEntrega(Carga carga, Guid lojaId) => Recusar("confirmar entrega");

    private void Recusar(string operacao) => throw new TransicaoInvalidaException(Nome, operacao);
}
