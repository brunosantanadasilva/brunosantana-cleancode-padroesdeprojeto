using Expedicao.Dominio.Alocacao;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Aplicacao.Dtos;

public sealed record NovoPedido(Guid LojaId, decimal PesoKg);

public sealed record NovoVeiculo(TipoDeVeiculo Tipo, string Placa);

public sealed record SolicitacaoDeMontagem(Guid VeiculoId, CriterioDeAlocacao Criterio);

public sealed record NovoDispositivo(string Identificador);

public sealed record ConfirmacaoDeEntrega(Guid CargaId, Guid LojaId);
