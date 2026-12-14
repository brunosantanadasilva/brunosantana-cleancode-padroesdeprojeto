using Compartilhado;
using Expedicao.Aplicacao.Portas;

namespace Expedicao.Aplicacao.Comum;

public static class ExtensoesDeRepositorio
{
    public static async Task<TEntidade> ObterExistenteAsync<TEntidade>(
        this IRepositorio<TEntidade> repositorio, Guid id) where TEntidade : class, IEntidade =>
        await repositorio.ObterPorIdAsync(id) ?? throw new RecursoNaoEncontradoException(typeof(TEntidade).Name, id);

    public static Task SalvarTodosAsync<TEntidade>(
        this IRepositorio<TEntidade> repositorio, IEnumerable<TEntidade> entidades) where TEntidade : class, IEntidade =>
        Task.WhenAll(entidades.Select(repositorio.SalvarAsync));
}
