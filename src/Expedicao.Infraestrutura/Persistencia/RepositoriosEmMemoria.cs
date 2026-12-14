using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Lojas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Infraestrutura.Persistencia;

public sealed class RepositorioDeLojasEmMemoria : RepositorioEmMemoria<Loja>, IRepositorioDeLojas;

public sealed class RepositorioDeVeiculosEmMemoria : RepositorioEmMemoria<Veiculo>, IRepositorioDeVeiculos;

public sealed class RepositorioDeCargasEmMemoria : RepositorioEmMemoria<Carga>, IRepositorioDeCargas;

public sealed class RepositorioDePedidosEmMemoria : RepositorioEmMemoria<Pedido>, IRepositorioDePedidos
{
    public Task<IReadOnlyList<Pedido>> ListarDisponiveisAsync() =>
        Task.FromResult<IReadOnlyList<Pedido>>(Entidades.Where(pedido => pedido.EstaDisponivel).ToList());
}
