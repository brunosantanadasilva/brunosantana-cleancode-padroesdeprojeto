using Expedicao.Dominio.Cargas;
using Expedicao.Dominio.Lojas;
using Expedicao.Dominio.Pedidos;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Aplicacao.Portas;

public interface IRepositorioDeLojas : IRepositorio<Loja>;

public interface IRepositorioDeVeiculos : IRepositorio<Veiculo>;

public interface IRepositorioDeCargas : IRepositorio<Carga>;

public interface IRepositorioDePedidos : IRepositorio<Pedido>
{
    Task<IReadOnlyList<Pedido>> ListarDisponiveisAsync();
}
