using Compartilhado;

namespace Expedicao.Aplicacao.Portas;

public interface IRepositorio<TEntidade> where TEntidade : class, IEntidade
{
    Task<TEntidade?> ObterPorIdAsync(Guid id);

    Task<IReadOnlyList<TEntidade>> ListarAsync();

    Task SalvarAsync(TEntidade entidade);
}
