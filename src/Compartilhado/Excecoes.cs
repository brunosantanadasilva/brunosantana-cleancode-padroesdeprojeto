namespace Compartilhado;

public abstract class RegraDeNegocioException(string mensagem) : Exception(mensagem);

public sealed class RecursoNaoEncontradoException(string recurso, Guid id)
    : Exception($"Registro não encontrado ({recurso} {id}). A lista pode estar desatualizada: atualize a página.");
