using Compartilhado;
using Expedicao.Dominio.Veiculos;

namespace Expedicao.Dominio.Cargas;

public sealed class CapacidadeExcedidaException(Veiculo veiculo, decimal pesoKg)
    : RegraDeNegocioException(
        $"A carga de {pesoKg:N0} kg excede a capacidade de {veiculo.CapacidadeKg:N0} kg do veículo {veiculo.Placa}.");

public sealed class CargaVaziaException()
    : RegraDeNegocioException("Não há pedidos disponíveis que caibam no veículo escolhido.");

public sealed class LojaForaDaCargaException(Guid lojaId, string codigoDaCarga)
    : RegraDeNegocioException($"A carga {codigoDaCarga} não leva pedidos para a loja {lojaId}.");

public sealed class TransicaoInvalidaException(string situacao, string operacao)
    : RegraDeNegocioException($"Uma carga na situação '{situacao}' não permite a operação '{operacao}'.");
