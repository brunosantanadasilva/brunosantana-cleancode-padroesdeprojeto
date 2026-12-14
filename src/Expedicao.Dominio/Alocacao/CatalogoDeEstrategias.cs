using Compartilhado;

namespace Expedicao.Dominio.Alocacao;

public sealed class CatalogoDeEstrategias(IEnumerable<IEstrategiaDeAlocacao> estrategias)
{
    private readonly IReadOnlyDictionary<CriterioDeAlocacao, IEstrategiaDeAlocacao> _estrategiasPorCriterio =
        estrategias.ToDictionary(estrategia => estrategia.Criterio);

    public IEstrategiaDeAlocacao Para(CriterioDeAlocacao criterio) =>
        _estrategiasPorCriterio.GetValueOrDefault(criterio) ?? throw new CriterioNaoSuportadoException(criterio);
}

public sealed class CriterioNaoSuportadoException(CriterioDeAlocacao criterio)
    : RegraDeNegocioException($"Não há estratégia registrada para o critério {criterio}.");
