using Expedicao.Aplicacao.Comum;
using Expedicao.Aplicacao.Dtos;
using Expedicao.Aplicacao.Portas;

namespace Expedicao.Aplicacao.CasosDeUso;

public sealed class RegistrarDispositivoDaLoja(IRepositorioDeLojas lojas)
{
    public async Task<LojaResumo> ExecutarAsync(Guid lojaId, NovoDispositivo dispositivo)
    {
        var loja = await lojas.ObterExistenteAsync(lojaId);
        loja.RegistrarDispositivo(dispositivo.Identificador);

        await lojas.SalvarAsync(loja);
        return LojaResumo.De(loja);
    }
}
