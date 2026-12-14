using Compartilhado;

namespace Expedicao.Dominio.Lojas;

public sealed class Loja(string nome, PrioridadeDaLoja prioridade) : IEntidade
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Nome { get; } = nome;
    public PrioridadeDaLoja Prioridade { get; } = prioridade;
    public string? IdentificadorDoDispositivo { get; private set; }

    public bool PodeReceberPush => !string.IsNullOrWhiteSpace(IdentificadorDoDispositivo);

    public void RegistrarDispositivo(string identificador) => IdentificadorDoDispositivo = identificador;
}
