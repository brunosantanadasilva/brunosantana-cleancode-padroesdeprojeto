using System.Text.Json.Serialization;
using Expedicao.Aplicacao.Avisos;
using Expedicao.Aplicacao.CasosDeUso;
using Expedicao.Aplicacao.Portas;
using Expedicao.Dominio.Alocacao;
using Expedicao.Dominio.Veiculos;
using Expedicao.Infraestrutura.Notificacoes;
using Expedicao.Infraestrutura.Persistencia;

namespace Expedicao.Web.Configuracao;

public static class RegistroDeServicos
{
    private const string ChaveDaCredencialFirebase = "Push:Firebase:ArquivoDeCredencial";

    public static IServiceCollection AdicionarExpedicao(this IServiceCollection servicos, IConfiguration configuracao)
    {
        servicos.ConfigureHttpJsonOptions(opcoes =>
            opcoes.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

        AdicionarDominio(servicos);
        AdicionarNotificador(servicos, configuracao[ChaveDaCredencialFirebase]);
        AdicionarPersistencia(servicos);
        AdicionarCasosDeUso(servicos);
        return servicos;
    }

    private static void AdicionarDominio(IServiceCollection servicos)
    {
        servicos.AddSingleton<FabricaDeVeiculo, FabricaDeCaminhaoGrande>();
        servicos.AddSingleton<FabricaDeVeiculo, FabricaDeCaminhaoPequeno>();
        servicos.AddSingleton<CatalogoDeFabricas>();

        servicos.AddSingleton<IEstrategiaDeAlocacao, AlocacaoPorPeso>();
        servicos.AddSingleton<IEstrategiaDeAlocacao, AlocacaoPorPrioridadeDaLoja>();
        servicos.AddSingleton<CatalogoDeEstrategias>();
    }

    private static void AdicionarNotificador(IServiceCollection servicos, string? arquivoDeCredencial)
    {
        servicos.AddSingleton<CaixaDeAvisosSimulados>();

        if (string.IsNullOrWhiteSpace(arquivoDeCredencial))
        {
            servicos.AddSingleton<INotificador, NotificadorSimulado>();
            return;
        }

        servicos.AddSingleton<INotificador>(provedor => NotificadorFirebase.Criar(
            arquivoDeCredencial,
            provedor.GetRequiredService<ILogger<NotificadorFirebase>>()));
    }

    private static void AdicionarPersistencia(IServiceCollection servicos)
    {
        servicos.AddSingleton<IRepositorioDeLojas, RepositorioDeLojasEmMemoria>();
        servicos.AddSingleton<IRepositorioDeVeiculos, RepositorioDeVeiculosEmMemoria>();
        servicos.AddSingleton<IRepositorioDePedidos, RepositorioDePedidosEmMemoria>();

        servicos.AddSingleton<RepositorioDeCargasEmMemoria>();
        servicos.AddSingleton<IRepositorioDeCargas>(provedor => new RepositorioDeCargasComAviso(
            provedor.GetRequiredService<RepositorioDeCargasEmMemoria>(),
            provedor.GetRequiredService<INotificador>()));
    }

    private static void AdicionarCasosDeUso(IServiceCollection servicos)
    {
        servicos.AddTransient<CadastrarPedido>();
        servicos.AddTransient<RegistrarVeiculo>();
        servicos.AddTransient<MontarCarga>();
        servicos.AddTransient<DespacharCarga>();
        servicos.AddTransient<ConfirmarEntregaNaLoja>();
        servicos.AddTransient<RegistrarDispositivoDaLoja>();
    }
}
