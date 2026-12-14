using Expedicao.Web.Configuracao;
using Expedicao.Web.Endpoints;
using Expedicao.Web.Login;

var builder = WebApplication.CreateBuilder(args);
var modoDeLogin = ModosDeLogin.Escolher(builder.Configuration);

builder.Services.AdicionarExpedicao(builder.Configuration);
modoDeLogin.RegistrarServicos(builder.Services);

var app = builder.Build();

app.UsarTratamentoDeErros();
app.UseDefaultFiles();
app.UseStaticFiles();
modoDeLogin.Ativar(app);

var api = app.MapGroup("/api");
modoDeLogin.Proteger(api);
api.MapearEndpointsDaExpedicao();

await DadosDeExemplo.PopularAsync(app.Services);
app.Run();
