using Compartilhado;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Expedicao.Web.Configuracao;

public static class TratamentoDeErros
{
    public static void UsarTratamentoDeErros(this WebApplication app) =>
        app.UseExceptionHandler(new ExceptionHandlerOptions
        {
            ExceptionHandler = ResponderAsync,
            SuppressDiagnosticsCallback = contexto => EhEsperada(contexto.Exception)
        });

    private static bool EhEsperada(Exception excecao) =>
        excecao is RegraDeNegocioException or RecursoNaoEncontradoException or BadHttpRequestException;

    private static Task ResponderAsync(HttpContext contexto)
    {
        var problema = Descrever(contexto.Features.Get<IExceptionHandlerFeature>()?.Error);

        contexto.Response.StatusCode = problema.Status ?? StatusCodes.Status500InternalServerError;
        return contexto.Response.WriteAsJsonAsync(problema);
    }

    private static ProblemDetails Descrever(Exception? excecao) => excecao switch
    {
        RegraDeNegocioException regra => Problema(StatusCodes.Status422UnprocessableEntity, regra.Message),
        RecursoNaoEncontradoException ausente => Problema(StatusCodes.Status404NotFound, ausente.Message),
        BadHttpRequestException invalida => Problema(StatusCodes.Status400BadRequest, invalida.Message),
        _ => Problema(StatusCodes.Status500InternalServerError, "Erro inesperado.")
    };

    private static ProblemDetails Problema(int status, string detalhe) =>
        new() { Status = status, Detail = detalhe };
}
