using System.Collections.Concurrent;
using Compartilhado;
using Expedicao.Aplicacao.Portas;

namespace Expedicao.Infraestrutura.Persistencia;

public abstract class RepositorioEmMemoria<TEntidade> : IRepositorio<TEntidade>
    where TEntidade : class, IEntidade
{
    private readonly ConcurrentDictionary<Guid, TEntidade> _entidades = new();

    protected IEnumerable<TEntidade> Entidades => _entidades.Values;

    public Task<TEntidade?> ObterPorIdAsync(Guid id) =>
        Task.FromResult(_entidades.GetValueOrDefault(id));

    public Task<IReadOnlyList<TEntidade>> ListarAsync() =>
        Task.FromResult<IReadOnlyList<TEntidade>>(Entidades.ToList());

    public Task SalvarAsync(TEntidade entidade)
    {
        _entidades[entidade.Id] = entidade;
        return Task.CompletedTask;
    }
}
