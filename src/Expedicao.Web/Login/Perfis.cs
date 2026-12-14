using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Authorization;

namespace Expedicao.Web.Login;

public static class Perfis
{
    public const string Operador = "Operador";
    public const string Motorista = "Motorista";

    private static readonly HashSet<string> Conhecidos = [Operador, Motorista];

    public static bool Existe([NotNullWhen(true)] string? perfil) => perfil is not null && Conhecidos.Contains(perfil);

    public static void CriarPoliticas(AuthorizationOptions opcoes)
    {
        foreach (var perfil in Conhecidos)
            opcoes.AddPolicy(perfil, politica => politica.RequireRole(perfil));
    }
}
