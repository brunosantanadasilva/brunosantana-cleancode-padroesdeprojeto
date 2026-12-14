using Compartilhado;

namespace Expedicao.Dominio.Veiculos;

public sealed class PlacaInvalidaException()
    : RegraDeNegocioException("A placa do veículo é obrigatória.");

public sealed class VeiculoEmUsoException(Veiculo veiculo)
    : RegraDeNegocioException($"O veículo {veiculo.Placa} já está em uma carga que ainda não foi entregue.");

public sealed class TipoDeVeiculoNaoSuportadoException(TipoDeVeiculo tipo)
    : RegraDeNegocioException($"Não há fábrica registrada para o tipo de veículo {tipo}.");
